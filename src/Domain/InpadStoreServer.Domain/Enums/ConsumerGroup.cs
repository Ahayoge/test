namespace InpadStoreServer.Domain.Enums;

public enum ConsumerGroup
{
    Unknown, // Неизвестно
    LivingHouseV1, // Жилые дома с плитам эл
    LivingHouseV2, // Жилые дома на твердом и газообразном топливе
    PublicCateringV1, // Предприятия общественного питания столовых
    PublicCateringV2, // Предприятия общественного питания ресторанов, кафе
    MiddleSchool, // Средние учебные заведения, библиотеки
    GeneralSchool, // Общеобразовательные школы, проф. тех училища
    ManagementEstablishment, // Организации и учреждения, проектные и кострукторские организации
    TradingCompanyV1, // Предприятия торговли односменных
    TradingCompanyV2, // Предприятия торговли полуторасменных, двухсменных
    Hostel, // Гостиницы
    Barbershop, // Парикмахерские
    Kindergarten, // Детские сады
    Hospital, // Поликлиники
    Atelier, // Ателье и комбинаты бытового обслуживания
    PublicUtilityCompany, // Предприятий коммунального обслуживания
    Cinema // Кинотеатры
}