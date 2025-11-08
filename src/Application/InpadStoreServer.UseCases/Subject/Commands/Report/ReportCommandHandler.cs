using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Subject.Models;

namespace InpadStoreServer.UseCases.Subject.Commands.Report;

internal sealed class ReportCommandHandler(IUnitOfWork unitOfWork) : ICommandHandler<ReportCommand, FileModel>
{
    public async Task<Result<FileModel>> Handle(ReportCommand request, CancellationToken cancellationToken)
    {
        var subject = await unitOfWork.SubjectRepository
            .GetByIdAsync(request.SubjectId, cancellationToken)
            .ConfigureAwait(false);

        if (subject is null)
            return SubjectErrors.NotFound(request.SubjectId);

        if (string.IsNullOrWhiteSpace(subject.ReportPath) || !File.Exists(subject.ReportPath))
            return SubjectErrors.NotFoundReport(subject.Uid);

        var filePath = subject.ReportPath;
        var bytes = await File.ReadAllBytesAsync(subject.ReportPath, cancellationToken).ConfigureAwait(false);
        return new FileModel(
            bytes,
            GetContentType(filePath),
            filePath);
    }
    
    private string GetContentType(string path)
    {
        var types = GetMimeTypes();
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return types[ext];
    }
    
    private Dictionary<string, string> GetMimeTypes()
    {
        return new Dictionary<string, string>
        {
            {".txt", "text/plain"},
            {".huffman", "text/plain"},
            {".pdf", "application/pdf"},
            {".doc", "application/vnd.ms-word"},
            {".docx", "application/vnd.ms-word"},
            {".xls", "application/vnd.ms-excel"},
            {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
            {".png", "image/png"},
            {".jpg", "image/jpeg"},
            {".jpeg", "image/jpeg"},
            {".gif", "image/gif"},
            {".csv", "text/csv"}
        };
    }
}