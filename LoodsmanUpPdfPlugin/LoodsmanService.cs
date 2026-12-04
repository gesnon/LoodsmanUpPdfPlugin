using Ascon.Plm.Loodsman.PluginSDK;
using LoodsmanUpPdfPlugin.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin
{
    internal sealed class LoodsmanService
    {
        private static readonly string[] EditableStates = { "Проектирование" };
        private static readonly string[] ReleasedStates = { "Утвержден", "Не разрешено к применению" };
        public static INetPluginCall PluginCall;

        public LoodsmanService(INetPluginCall pluginCall)
        {
            if (pluginCall == null) throw new ArgumentNullException("client");
            PluginCall = pluginCall;
        }

        public LoodsmanObject GetInfoAboutVersion(int id, int mode)
        {
            DataTable product = PluginCall.GetDataTable("GetInfoAboutVersion", new object[] { "", "", "", id, mode });

            if (product.Rows.Count > 0)
            {
                LoodsmanObject loodsmanObject = LoodsmanObject.Create(product.Rows[0]);


                return loodsmanObject;
            }

            return null;
        }

        public LoodsmanObject GetInfoAboutVersion(string type, string name, double version, int mode)
        {
            DataTable product = PluginCall.GetDataTable("GetInfoAboutVersion", new object[] { type, name, $"{version}.0", "", 15 });

            if (product.Rows.Count > 0)
            {
                LoodsmanObject loodsmanObject = LoodsmanObject.Create(product.Rows[0]);


                return loodsmanObject;
            }

            return null;
        }
    }
}
