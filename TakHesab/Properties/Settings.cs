namespace TakHesab.Properties
{
    using System;
    using System.CodeDom.Compiler;
    using System.Configuration;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;

    [CompilerGenerated, GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
    internal sealed class Settings : ApplicationSettingsBase
    {
        private static Settings defaultInstance;

        static Settings()
        {
            Class16.AhRyqQNzr6TmT();
            defaultInstance = (Settings) SettingsBase.Synchronized(new Settings());
        }

        public Settings()
        {
            Class16.AhRyqQNzr6TmT();
        }

        [SpecialSetting(SpecialSetting.WebServiceUrl), DebuggerNonUserCode, ApplicationScopedSetting, DefaultSettingValue("http://parsasms.com/webservice/v2.asmx")]
        public string ___Hesab_SMSService_v2
        {
            get
            {
                return (string) this["___Hesab_SMSService_v2"];
            }
        }

        [DefaultSettingValue("Data Source=FATEMEH-PC\\NHWMSI;Initial Catalog=\"8DFA7E7012B6A1C66D2E736170A492C8_1GOLDLA-NEW2221F\\TAKHESAB11 FINAL WITH MOBILELIST A6 RESID\\TAKHESAB\\BIN\\RELEASE\\N_HESABDATA.MDF\";Integrated Security=True"), ApplicationScopedSetting, SpecialSetting(SpecialSetting.ConnectionString), DebuggerNonUserCode]
        public string _8DFA7E7012B6A1C66D2E736170A492C8_1GOLDLA_NEW2221F_TAKHESAB11_FINAL_WITH_MOBILELIST_A6_RESID_TAKHESAB_BIN_RELEASE_N_HESABDATA_MDFConnectionString
        {
            get
            {
                return (string) this["_8DFA7E7012B6A1C66D2E736170A492C8_1GOLDLA_NEW2221F_TAKHESAB11_FINAL_WITH_MOBILELIST_A6_RESID_TAKHESAB_BIN_RELEASE_N_HESABDATA_MDFConnectionString"];
            }
        }

        public static Settings Default
        {
            get
            {
                return defaultInstance;
            }
        }

        [DebuggerNonUserCode, ApplicationScopedSetting, DefaultSettingValue(@"Data Source=.\NHWMSI;AttachDbFilename=|DataDirectory|\n_hesabdata.mdf;user id = sa;password = nhesabwmsco"), SpecialSetting(SpecialSetting.ConnectionString)]
        public string n_hesabdataConnectionString
        {
            get
            {
                return (string) this["n_hesabdataConnectionString"];
            }
        }

        [DefaultSettingValue("Data Source=HEDIEH-PC;Initial Catalog=n_hesabdata;Integrated Security=True"), DebuggerNonUserCode, SpecialSetting(SpecialSetting.ConnectionString), ApplicationScopedSetting]
        public string n_hesabdataConnectionString1
        {
            get
            {
                return (string) this["n_hesabdataConnectionString1"];
            }
        }

        [DefaultSettingValue(@"Data Source=FATEMEH-PC\NHWMSI;Initial Catalog=n_hesabdata;Integrated Security=True"), SpecialSetting(SpecialSetting.ConnectionString), DebuggerNonUserCode, ApplicationScopedSetting]
        public string n_hesabdataConnectionString2
        {
            get
            {
                return (string) this["n_hesabdataConnectionString2"];
            }
        }
    }
}

