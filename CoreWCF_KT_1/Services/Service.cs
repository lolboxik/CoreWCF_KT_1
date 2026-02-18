using CoreWcfDemo.Server.Contracts;

namespace CoreWcfDemo.Server.Services
{
    public class Service : IService
    {
        public string GetData(int value)
        {
            return $"Вы ввели: {value}";
        }

        public CompositeType GetObject(CompositeType obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            if (obj.BoolValue)
            {
                obj.StringValue += "Добавлено через TCP/HTTP";
            }
            return obj;
        }
    }
}