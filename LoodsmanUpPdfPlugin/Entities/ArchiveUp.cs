using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin.Entities
{
    public class ArchiveUp : LoodsmanObject
    {
        public ProjectUp ProjectUp { get; set; }
        public Action Action { get; set; }

        public ArchiveUp PreviousArchiveVersion { get; set; }
        public ArchiveUp()
        {

        }
        public ArchiveUp(LoodsmanObject loodsmanObject)
        {
            this.Type = loodsmanObject.Type;
            this.Name = loodsmanObject.Name;
            this.Version = loodsmanObject.Version;
            this.State = loodsmanObject.State;
            this.LoodsmanID = loodsmanObject.LoodsmanID;
            this.AccessLevel = loodsmanObject.AccessLevel;
            this.Documents = new List<LoodsmanObject>();
        }

        public ArchiveUp(ProjectUp projectUP)
        {
            this.Type = projectUP.Type;
            this.Name = projectUP.Name;
            this.Version = projectUP.Version;
            this.State = projectUP.State;
            this.LoodsmanID = 0;
            this.AccessLevel = projectUP.AccessLevel;
            this.Documents = new List<LoodsmanObject>();
            this.ProjectUp = projectUP;
        }
        public static ArchiveUp CreateInProject(ProjectUp projectUp, string code)
        {
            ArchiveUp archiveUp = new ArchiveUp();

            archiveUp.Type = projectUp.Type;
            archiveUp.Name = $"{projectUp.Name} {code}";
            archiveUp.Action = Action.CreateNew;
            archiveUp.ProjectUp = projectUp;

            return archiveUp;
        }
        public ArchiveUp(ArchiveUp previousArchiveVersion)
        {
            this.Type = previousArchiveVersion.Type;
            this.Name = previousArchiveVersion.Name;
            this.Documents = new List<LoodsmanObject>();
            this.PreviousArchiveVersion = previousArchiveVersion;
        }
    }
}
