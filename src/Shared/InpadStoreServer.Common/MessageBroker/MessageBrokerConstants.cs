namespace InpadStoreServer.Common.MessageBroker;

public static class MessageBrokerConstants
{
    public static class Exchanges
    {
        public const string InpadStore = "inpadstore";
    }

    public static class RoutingKeys
    {
        public const string SendEmail = "send_email";
    }
}