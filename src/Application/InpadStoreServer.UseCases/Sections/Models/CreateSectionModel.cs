using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Sections.Models;

public class CreateSectionModel
{
    public required SectionModel Section { get; set; }

    public List<CreateConsumerModel> Consumers { get; set; } = [];
}