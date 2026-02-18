using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading.Tasks;

namespace CoreWcfDemo.Client.Http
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
                var endpointAddress = new EndpointAddress("http://localhost:5000/Service.svc");
                var binding = new BasicHttpBinding();

                var factory = new ChannelFactory<IService>(binding, endpointAddress);
                var client = factory.CreateChannel();

                var response1 = await client.GetDataAsync(42);
                Console.WriteLine($"[HTTP] GetData(42) -> {response1}");

                var input = new CompositeType { BoolValue = true, StringValue = "Тест" };
                var response2 = await client.GetObjectAsync(input);
                Console.WriteLine($"[HTTP] GetObject(BoolValue=true, 'Тест') -> StringValue = '{response2.StringValue}'");

                ((ICommunicationObject)client).Close();
                factory.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HTTP] Ошибка: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}