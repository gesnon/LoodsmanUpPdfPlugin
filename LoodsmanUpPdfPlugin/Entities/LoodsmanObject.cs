using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin.Entities
{
    public class LoodsmanObject
    {
        public string Type { get; set; }
        public int LoodsmanID { get; set; }
        public string Name { get; set; }
        public double Version { get; set; }
        public string State { get; set; }
        public string NewState { get; set; }
        public int Locked { get; set; }
        public string LinkID { get; set; }
        public int AccessLevel { get; set; }
        public List<LoodsmanObject> Documents { get; set; }
        public List<LoodsmanObject> ConnectedLoodsmanObjects { get; set; }



        public static LoodsmanObject Create(DataRow row)
        {
            string type = row["_TYPE"].ToString();
            string name = row["_PRODUCT"].ToString();
            int loodsmanID = int.Parse(row["_ID_VERSION"].ToString());
            string version = row["_VERSION"].ToString();
            string state = row["_STATE"].ToString();
            int accessLevel = int.Parse(row["_ACCESSLEVEL"].ToString());

            int locked = 3;

            if (row["_LOCKED"].ToString() == "0")
            {
                locked = 0;
            }
            if (row["_LOCKED"].ToString() == "1")
            {
                locked = 1;
            }
            if (row["_LOCKED"].ToString() == "2")
            {
                locked = 2;
            }

            LoodsmanObject result = new LoodsmanObject
            {
                Type = type,
                Name = name,
                LoodsmanID = loodsmanID,
                Version = double.Parse(version),
                State = state,
                Locked = locked,
                AccessLevel = accessLevel,
                Documents = new List<LoodsmanObject>(),
                ConnectedLoodsmanObjects = new List<LoodsmanObject>()
            };
            return result;
        }

        public static List<LoodsmanObject> CreateList(DataTable dataTable)
        {
            List<LoodsmanObject> result = new List<LoodsmanObject>();

            foreach (DataRow row in dataTable.Rows)
            {
                result.Add(Create(row));
            }

            return result;
        }

        public LoodsmanObject()
        {

        }
        public LoodsmanObject(HeaderLoodsmanObject loodsmanObject)
        {
            Type = loodsmanObject.Type;
            Name = loodsmanObject.Name;
            LoodsmanID = loodsmanObject.LoodsmanID;
            Version = loodsmanObject.Version;
            State = loodsmanObject.State;
            Locked = loodsmanObject.Locked;
            AccessLevel = loodsmanObject.AccessLevel;
        }
        public LoodsmanObject(ProjectUp loodsmanObject)
        {
            Type = loodsmanObject.Type;
            Name = loodsmanObject.Name;
            LoodsmanID = loodsmanObject.LoodsmanID;
            Version = loodsmanObject.Version;
            State = loodsmanObject.State;
            Locked = loodsmanObject.Locked;
            AccessLevel = loodsmanObject.AccessLevel;
        }
        public override string ToString()
        {
            return $"{Type} {Name} {Version}.0";
        }
    }
}
