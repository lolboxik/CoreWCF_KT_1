using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading.Tasks;

namespace CoreWcfDemo.Client.Tcp
{
    [ServiceContract]
    public interface IService
    {
        [OperationContract]
        Task<string> GetDataAsync(int value);

        [OperationContract]
        Task<CompositeType> GetObjectAsync(CompositeType obj);
    }

    [DataContract]
    public class CompositeType
    {
        [DataMember]
        public bool BoolValue { get; set; } = true;

        [DataMember]
        public string StringValue { get; set; } = "Привет, ";
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var endpointAddress = new EndpointAddress("net.tcp://localhost:808/Service.svc/tcp");
                var binding = new NetTcpBinding
                {
                    MaxReceivedMessageSize = 65536,
                    Security = new NetTcpSecurity { Mode = SecurityMode.None } // должно совпадать с сервером
                };

                var factory = new ChannelFactory<IService>(binding, endpointAddress);
                var client = factory.CreateChannel();

                var response1 = await client.GetDataAsync(100);
                Console.WriteLine($"[TCP] GetData(100) -> {response1}");

                var input = new CompositeType { BoolValue = false, StringValue = "TCP" };
                var response2 = await client.GetObjectAsync(input);
                Console.WriteLine($"[TCP] GetObject(BoolValue=false, 'TCP') -> StringValue = '{response2.StringValue}'");

                ((ICommunicationObject)client).Close();
                factory.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TCP] Ошибка: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}