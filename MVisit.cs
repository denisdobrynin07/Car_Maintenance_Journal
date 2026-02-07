using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace Assignment4_Dobrynin
{
    internal class MVisit //MVisit - Maintenance Visit
    {
        const string SAVEFILE = "d:\\ProgrammingClass\\Temp\\MaintenanceJournal.txt";
        const char FIELD_DELIMITER = '|';

        private static Dictionary<int, MVisit> all = new Dictionary<int, MVisit>();

        public static int MaxID = 0;

        private int ID;
        public string date;
        public int kilometrage;
        public string activity;
        public string materials;
        public string company;
        public string companyphone;
        public string companyemail;
        public int nextregvisit;
        public string comments;

        public MVisit(string date, int kilometrage, string activity, string materials,
            string company, string companyphone, string companyemail, int nextregvisit, string comments)
        {
            this.ID = ++MaxID;
            this.date = date;
            this.kilometrage = kilometrage;
            this.activity = activity;
            this.materials = materials;
            this.company = company;
            this.companyphone = companyphone;
            this.companyemail = companyemail;
            this.nextregvisit = nextregvisit;
            this.comments = comments;
            all.Add(this.ID, this);
        }

        private MVisit(string line)
        {
            string[] data = line.Split(FIELD_DELIMITER);
            ID = int.Parse(data[0]);
            if (MVisit.MaxID < ID)
                MVisit.MaxID = ID;
            date = data[1];
            kilometrage = int.Parse(data[2]);
            activity = data[3];
            materials = data[4];
            company = data[5];
            companyphone = data[6];
            companyemail = data[7];
            nextregvisit = int.Parse(data[8]);
            comments = data[9];
            all.Add(this.ID, this);
        }

        public int GetID()
            { return ID; }

        public static MVisit GetByID(int IDParam)
        {
            return all[IDParam];
        }

        public static void RemoveByID(int IdParam)
        {
            MVisit.all.Remove(IdParam);
        }

        public static List<MVisit> GetAllMVisits()
        {
            return new List<MVisit>(MVisit.all.Values);
        }

        public static List<string> GetAllActivities()
        {
            List<string> allactivites = new List<string>();
            allactivites.Add("");
            foreach (MVisit MV in GetAllMVisits())
            {
                string[] arract = MV.activity.Split(',');
                foreach (string act in arract)
                {
                    if (allactivites.Contains(act.Trim())) continue;
                    allactivites.Add(act.Trim());
                }
            }
            return allactivites;
        }
        
        private string ConstructStringToSave()
        {
            string result = ID.ToString() + FIELD_DELIMITER + date + FIELD_DELIMITER + kilometrage.ToString() + FIELD_DELIMITER + activity + FIELD_DELIMITER + materials + FIELD_DELIMITER
                + company + FIELD_DELIMITER + companyphone.ToString() + FIELD_DELIMITER + companyemail + FIELD_DELIMITER + nextregvisit + FIELD_DELIMITER
                + comments;
            return result;
        }

        public static void SaveAll()
        {
            StreamWriter f0ut = new StreamWriter(SAVEFILE);
            foreach (MVisit MV in MVisit.all.Values)
            {
                f0ut.WriteLine(MV.ConstructStringToSave());
            }
            f0ut.Close();
        }

        public static void Load()
        {
            if (!File.Exists(MVisit.SAVEFILE)) 
                return;
            string alldata = File.ReadAllText(MVisit.SAVEFILE);
            String[] lines = alldata.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (String line in lines)
            {
                if (String.IsNullOrEmpty(line) || line == "\r") continue;
                MVisit MV = new MVisit(line);
            }
        }

        public static bool ValidateEmail(string emailaddress)
        {
            if (emailaddress.Length > 320) return false;

            if (!emailaddress.Contains('@')) return false;

            string[] address = emailaddress.Split('@');
            if (address.Length != 2) return false;

            string local = address[0];
            string domain = address[1];

            if (string.IsNullOrEmpty(local)) return false;
            if (string.IsNullOrEmpty(domain)) return false;

            if (local.Length > 64) return false;
            if (domain.Length > 255) return false;


            foreach (char c in local)
            {
                if (!char.IsLetterOrDigit(c) && c != '.' && c != '_' && c != '-') return false;
            }
            // Perfectly following the standart would be too hard, so I simplified it

            if (local.StartsWith('.')) return false;
            if (local.EndsWith('.')) return false;

            if (local.Contains('.'))
            {
                string[] localarr = local.Split('.');
                foreach (string s in localarr)
                {
                    if (s == "") return false;
                    else continue;
                }
            }

            foreach (char c in domain)
            {
                if (!char.IsLetterOrDigit(c) && c != '.' && c != '-') return false;
            }


            if (!domain.Contains(".")) return false;
            if (domain.StartsWith('.') || domain.StartsWith('-')) return false;
            if (domain.EndsWith('.') || domain.EndsWith('-')) return false;

            string[] domainparts = domain.Split(".");
            if (domainparts.Length < 2) return false;

            string topleveldomain = domainparts.Last();

            if (string.IsNullOrEmpty(topleveldomain)) return false;
            if (topleveldomain.Length < 2) return false;

            if (int.TryParse(topleveldomain, out int result)) return false;

            return true;
        }
    }
}
