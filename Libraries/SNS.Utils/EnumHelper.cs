using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SNS.Utils
{

    public static class EnumHelper
    {
        /// <summary>
        /// Obtener atributos para los valores de la enumeración
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumVal"></param>
        /// <returns></returns>
        public static string GetDescriptionAttribute(this Enum enumVal)
        {
            try
            {
                var type = enumVal.GetType();
                var memInfo = type.GetMember(enumVal.ToString());
                var attributes = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                return (attributes.Length > 0) ? ((DescriptionAttribute)attributes[0]).Description : null;
            }
            catch
            {
                return null;
            }
        }

        public static List<EnumItem> GetEnumList<T>() where T : struct, IConvertible
        {
            try
            {
                List<EnumItem> retValue = new List<EnumItem>();
                foreach (Enum value in Enum.GetValues(typeof(T)))
                    retValue.Add(new EnumItem() { Id = Convert.ToInt32(value), Descripcion = GetDescriptionAttribute(value) });
                return retValue;
            }
            catch
            {
                return null;
            }
        }
    }

    public class EnumItem
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
    }
}
