using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin.Entities
{
    public class HeaderLoodsmanObject : LoodsmanObject
    {

        public ProjectUp ProjectUP { get; set; }

        public List<string> Errors { get; set; }

        public string FilePath { get; set; }

        public HeaderLoodsmanObject(LoodsmanObject loodsmanObject)
        {
            this.Type = loodsmanObject.Type;
            this.Name = loodsmanObject.Name;
            this.Version = loodsmanObject.Version;
            this.State = loodsmanObject.State;
            this.LoodsmanID = loodsmanObject.LoodsmanID;
            this.AccessLevel = loodsmanObject.AccessLevel;
            this.Documents = new List<LoodsmanObject>();
            this.ProjectUP = new ProjectUp();
            this.Errors = new List<string>();
            FilePath = "";
        }

        public void SetProject(ProjectUp projectUp)
        {
            this.ProjectUP = projectUp;
        }

    }
}
