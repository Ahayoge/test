using AutoMapper;
using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using OfficeOpenXml;

namespace InpadStoreServer.UseCases.Subject.Commands.Calculate;

internal sealed class CalculateCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : ICommandHandler<CalculateCommand, CalculationInfo>
{
    private const string ReportFolderName = "Reports";
    private const string ExcelExtension = ".xlsx";
    private const string WorksheetName = "Расчёт Эл";

    public async Task<Result<CalculationInfo>> Handle(CalculateCommand request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
        {
            return SubjectErrors.NotFound(request.SubjectId);
        }
        
        subject.Calculate();
        
        var result = GetCalculateResult(subject);
        subject.ReportPath = GenerateReport(result);
        unitOfWork.SubjectRepository.Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return result;
    }

    private CalculationInfo GetCalculateResult(Domain.Subject subject)
    {
        var sections = new List<SectionInfo>();
        var sum = 0.0;
        foreach (var section in subject.Sections)
        {
            var inputs = MapToInputInfo(section.Inputs);
            sum += inputs.Select(x => x.Result).Sum(x => x.RatedPower);
            var emergencyInputs = MapToInputInfo(section.EmergencyInputs);
            sections.Add(new(section.Name, inputs, emergencyInputs));
        }
        return new CalculationInfo(sections, sum, subject.Name);
    }

    private List<InputInfo> MapToInputInfo(List<Input> inputs)
    {
        List<InputInfo> inputsInfos = [];
        foreach (var input in inputs)
        {
            if (input.Consumers.Count == 0)
                continue;
            var consumers = input.Consumers
                .OrderByDescending(x => x.RatedPower)
                .Select(mapper.Map<ConsumerInfo>)
                .ToList();
            var resultInfo = ResultInfo.Create(consumers, input.Name);
            var inputInfo = new InputInfo(input.Name, consumers, resultInfo);
            inputsInfos.Add(inputInfo);
        }

        return inputsInfos;
    }
    
    //TODO: feat after test adding saving to Yandex Object Storage
    private string GenerateReport(CalculationInfo result)
    {
        var baseDirectory = Path.Combine(Directory.GetCurrentDirectory(), ReportFolderName);
        CreateDirectoryIfNeeded(baseDirectory);
        var fileName = Path.GetRandomFileName().Split('.').First();
        var path = Path.Combine(baseDirectory, $"{fileName}{ExcelExtension}");
        
        using var ep = new ExcelPackage();
        var ws = ep.Workbook.Worksheets.Add(WorksheetName);
        var excelReporter = new ExcelReporter(ws, result);
        excelReporter.BuildReport();
        ep.SaveAs(path);

        return path;
    }

    private void CreateDirectoryIfNeeded(string directory)
    {
        if(Directory.Exists(directory) is false)
            Directory.CreateDirectory(directory);
    }
}