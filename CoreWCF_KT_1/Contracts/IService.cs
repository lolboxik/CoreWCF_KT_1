using System.Runtime.Serialization;
using CoreWCF;

namespace CoreWcfDemo.Server.Contracts
{
    [ServiceContract]
    public interface IService
    {
        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetObject(CompositeType obj);
    }

    // Контракт данных
    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Привет, ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }
}