using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin.Entities
{
    public class ProjectUp : LoodsmanObject
    {
        public List<ArchiveUp> Archives { get; set; }
        public Action Action { get; set; }
        public ProjectUp PreviousProjectVersion { get; set; }
        public ProjectUp()
        {
            this.Archives = new List<ArchiveUp>();
        }
        public ProjectUp(LoodsmanObject loodsmanObject)
        {
            this.Type = loodsmanObject.Type;
            this.Name = loodsmanObject.Name;
            this.Version = loodsmanObject.Version;
            this.State = loodsmanObject.State;
            this.LoodsmanID = loodsmanObject.LoodsmanID;
            this.AccessLevel = loodsmanObject.AccessLevel;
            this.Documents = new List<LoodsmanObject>();
            this.Archives = new List<ArchiveUp>();

        }

        public ProjectUp(ProjectUp previousProjectVersion)
        {
            this.Type = previousProjectVersion.Type;
            this.Name = previousProjectVersion.Name;
            this.Documents = new List<LoodsmanObject>();
            this.Archives = new List<ArchiveUp>();
            this.PreviousProjectVersion = previousProjectVersion;
        }
    }
}
