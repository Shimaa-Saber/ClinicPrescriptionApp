using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

public static class DatabaseInitializer
{
    public static void InitializeDatabase()
    {
        string folder = Application.StartupPath;
        string filePath = Path.Combine(folder, "clinic.db");


        string dbPath = $"Data Source={filePath};";

        using (var connection = new SQLiteConnection(dbPath))
        {
            connection.Open();

            // 🟢 جدول المرضى
            string createPatients = @"CREATE TABLE IF NOT EXISTS Patients (
                PatientID INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT,
                Age INTEGER,
                Gender TEXT,
                Phone TEXT
            );";
            using (var cmd = new SQLiteCommand(createPatients, connection)) cmd.ExecuteNonQuery();

            // 🟢 جدول الأدوية
            string createMedicines = @"CREATE TABLE IF NOT EXISTS Medicines (
                MedicineID INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT
            );";
            using (var cmd = new SQLiteCommand(createMedicines, connection)) cmd.ExecuteNonQuery();

            // 🟢 جدول الروشتات
            string createPrescriptions = @"CREATE TABLE IF NOT EXISTS Prescriptions (
                PrescriptionID INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientID INTEGER,
                Date TEXT,
                Notes TEXT,
                FOREIGN KEY(PatientID) REFERENCES Patients(PatientID)
            );";
            using (var cmd = new SQLiteCommand(createPrescriptions, connection)) cmd.ExecuteNonQuery();

            // 🟢 تفاصيل الروشتة
            string createPrescriptionDetails = @"CREATE TABLE IF NOT EXISTS PrescriptionDetails (
                DetailID INTEGER PRIMARY KEY AUTOINCREMENT,
                PrescriptionID INTEGER,
                MedicineID INTEGER,
                Dosage TEXT,
                Duration TEXT,
                FOREIGN KEY(PrescriptionID) REFERENCES Prescriptions(PrescriptionID),
                FOREIGN KEY(MedicineID) REFERENCES Medicines(MedicineID)
            );";
            using (var cmd = new SQLiteCommand(createPrescriptionDetails, connection)) cmd.ExecuteNonQuery();

            // 🟢 جدول المستخدمين
            string createUsers = @"CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT,
                Password TEXT,
                Role TEXT
            );";
            using (var cmd = new SQLiteCommand(createUsers, connection)) cmd.ExecuteNonQuery();

            string insertDoctor = @"INSERT INTO Users (Username, Password, Role)
                                    SELECT 'doctor', '1234', 'Doctor'
                                    WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'doctor');";
            using (var cmd = new SQLiteCommand(insertDoctor, connection)) cmd.ExecuteNonQuery();


            
            string[] defaultMedicines = new string[]
     {

"حمض الفوليك",
"حديد (Ferrous Sulfate)",
"كالسيوم كربونات",
"ماغنسيوم",
"فيتامين D",
"فيتامين B12",
"فيتامين C",
"فيتامين E",
"حمض الأوميغا 3",
"باراسيتامول (Panadol)",
"أسبرين جرعة منخفضة (Baby Aspirin)",
"لبوس جليسرين",
"أوميبرازول (للحموضة)",
"رانيتيدين",
"مكملات متعددة للحوامل (Materna, Pregnacare)",
"برجناكير كبسولات",
"ماترنا أقراص",
"فوليك أسيد 5 مجم",
"ميفوليت أقراص",
"أوميجا 3 بلس",
"كالسيوم د3 فورت",
"حديد فيروترون كبسولات",
"فريموستون أقراص",
"دوفاستون أقراص",
"بريمولوت إن أقراص",

// 🔹 مسكنات وخافض حرارة
"باراسيتامول 500 مجم",
"بنادول أقراص",
"سيتال أقراص",
"كونجستال أقراص",
"بروفين 400 مجم",
"فولتارين جل",
"كيتوفان كبسولات",
"موبيك أقراص",
"كيتولاك أمبول",
"سولبادين أقراص",
"ترامادول أقراص",
"نابروكسين أقراص",

// 🔹 مضادات حيوية
"أوجمنتين 1 جم",
"أموكسيل 500 مجم",
"سيفوتاكس حقن",
"سوبراكس كبسولات",
"كلاريثرومايسين 500 مجم",
"ازيثروميسين 500 مجم",
"سيفيكسيم أقراص",
"ليفوفلوكساسين أقراص",
"سيبروفلوكساسين أقراص",
"دوكسيسايكلين كبسولات",
"ميترونيدازول (فلاجيل) أقراص",
"كليندامايسين كبسولات",

// 🔹 فيتامينات ومعادن
"فيتامين C 1000 مجم",
"سنتروم أقراص",
"زنكترون كبسولات",
"كالسيترون أقراص",
"فيروجلوبين كبسولات",
"هايدروكسى كوبالامين حقن",
"أكتيفيت أقراص",
"مينيرافيت كبسولات",
"جنكو بيلوبا كبسولات",
"كالماج كبسولات",


"بونين كبسولات",
"دومبي أقراص",
"ناوزين شراب",
"ميتوكلوبراميد أقراص",
"أوندانسيترون أقراص",


"أوميبرازول كبسولات",
"لانسوبرازول كبسولات",
"بانتوبرازول أقراص",
"إيزوميبرازول أقراص",
"موتيليوم أقراص",
"جافيسكون شراب",
"ديجستين أقراص",
"كولونا أقراص",
"ديسفلاتيل أقراص",


"سيتريزين أقراص",
"لوراتادين أقراص",
"كلاريتين أقراص",
"إيباستين أقراص",
"أفاميس بخاخ",
"فنتولين بخاخ",
"سيريتايد بخاخ",
"بريدو أقراص",
"مونتيلوكاست أقراص",


"أملوديبين 5 مجم",
"كونكور 5 مجم",
"إندرال أقراص",
"كابوتين أقراص",
"كارديفالول أقراص",
"لوزارتان أقراص",
"فالسارتان أقراص",
"إنابريل أقراص",
"أتينولول أقراص",
"هيباتون أقراص",


"إنسولين ميكستارد",
"إنسولين لانتوس",
"جلوكوفاج أقراص",
"داونيل أقراص",
"جالفس مت أقراص",
"أماريل أقراص",
"أكتوس أقراص",


"أتورفا أقراص",
"ليبيتور أقراص",
"زوكور أقراص",
"روسوفاستاتين أقراص",
"كريستور أقراص",


"ديكلوفيناك صوديوم أقراص",
"فولتارين أقراص",
"نابروسين أقراص",
"سولوبريد أقراص",
"كورتيزون أقراص",
"ميثوتريكسات أقراص",

"زاناكس أقراص",
"ليكسوتانيل أقراص",
"فافرين أقراص",
"سيبرالكس أقراص",
"بروزاك كبسولات",
"سيرترالين أقراص",


"بيرفيناكس كريم",
"كيتوكونازول شامبو",
"إيبوبروفين 200 مجم",
"مرهم ميبو",
"جلسرين كريم",
"بنسيتمين بخاخ",
"أسيكلوفير أقراص",
"ديفلوكان كبسولات",
"هيليوكس كريم",

"Folic Acid",
"Ferrous Sulfate (Iron)",
"Calcium Carbonate",
"Magnesium",
"Vitamin D",
"Vitamin B12",
"Vitamin C",
"Vitamin E",
"Omega-3",
"Paracetamol (Panadol)",
"Low Dose Aspirin (Baby Aspirin)",
"Glycerin Suppository",
"Omeprazole",
"Ranitidine",
"Materna (Multivitamin)",
"Pregnacare Capsules",
"Materna Tablets",
"Folic Acid 5mg",
"Mevolit Tablets",
"Omega-3 Plus",
"Calcium D3 Forte",
"Ferotron Capsules",
"Femoston Tablets",
"Duphaston Tablets",
"Primolut-N Tablets",

// 🔹 Painkillers & Antipyretics
"Paracetamol 500mg",
"Panadol Tablets",
"Cetal Tablets",
"Congestal Tablets",
"Brufen 400mg",
"Voltaren Gel",
"Ketofan Capsules",
"Mobic Tablets",
"Ketolac Injection",
"Solpadeine Tablets",
"Tramadol Tablets",
"Naproxen Tablets",

// 🔹 Antibiotics
"Augmentin 1g",
"Amoxil 500mg",
"Cefotax Injection",
"Suprax Capsules",
"Clarithromycin 500mg",
"Azithromycin 500mg",
"Cefixime Tablets",
"Levofloxacin Tablets",
"Ciprofloxacin Tablets",
"Doxycycline Capsules",
"Metronidazole (Flagyl) Tablets",
"Clindamycin Capsules",

// 🔹 Vitamins & Minerals
"Vitamin C 1000mg",
"Centrum Tablets",
"Zinctron Capsules",
"Calcitron Tablets",
"Feroglobin Capsules",
"Hydroxycobalamin Injection",
"Activit Tablets",
"Mineravit Capsules",
"Ginkgo Biloba Capsules",
"Calmag Capsules",

// 🔹 Nausea & Vomiting
"Bonin Capsules",
"Domperidone (Dompy) Tablets",
"Nausin Syrup",
"Metoclopramide Tablets",
"Ondansetron Tablets",

// 🔹 Digestive System
"Omeprazole Capsules",
"Lansoprazole Capsules",
"Pantoprazole Tablets",
"Esomeprazole Tablets",
"Motilium Tablets",
"Gaviscon Syrup",
"Digestin Tablets",
"Colona Tablets",
"Disflatyl Tablets",

// 🔹 Allergy & Respiratory
"Cetirizine Tablets",
"Loratadine Tablets",
"Clarityne Tablets",
"Ebastine Tablets",
"Avamys Spray",
"Ventolin Inhaler",
"Seretide Inhaler",
"Predo Tablets",
"Montelukast Tablets",

// 🔹 Heart & Blood Pressure
"Amlodipine 5mg",
"Concor 5mg",
"Inderal Tablets",
"Capoten Tablets",
"Cardivalol Tablets",
"Losartan Tablets",
"Valsartan Tablets",
"Enalapril Tablets",
"Atenolol Tablets",
"Hepaton Tablets",

// 🔹 Diabetes
"Insulin Mixtard",
"Insulin Lantus",
"Glucophage Tablets",
"Daonil Tablets",
"Galvus Met Tablets",
"Amaryl Tablets",
"Actos Tablets",

// 🔹 Cholesterol
"Atorva Tablets",
"Lipitor Tablets",
"Zocor Tablets",
"Rosuvastatin Tablets",
"Crestor Tablets",

// 🔹 Anti-inflammatory & Arthritis
"Diclofenac Sodium Tablets",
"Voltaren Tablets",
"Naprosyn Tablets",
"Solupred Tablets",
"Cortisone Tablets",
"Methotrexate Tablets",

// 🔹 Psychiatric & Sedatives
"Xanax Tablets",
"Lexotanil Tablets",
"Faverin Tablets",
"Cipralex Tablets",
"Prozac Capsules",
"Sertraline Tablets",

// 🔹 Topical & General
"Perfinax Cream",
"Ketoconazole Shampoo",
"Ibuprofen 200mg",
"Mebo Ointment",
"Glycerin Cream",
"Bensitamine Spray",
"Acyclovir Tablets",
"Diflucan Capsules",
"Heliux Cream"
     };


            foreach (var med in defaultMedicines)
            {
                string insertMedicine = @"INSERT INTO Medicines (Name)
                                          SELECT @name
                                          WHERE NOT EXISTS (SELECT 1 FROM Medicines WHERE Name = @name);";
                using (var cmd = new SQLiteCommand(insertMedicine, connection))
                {
                    cmd.Parameters.AddWithValue("@name", med);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
