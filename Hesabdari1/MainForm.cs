using Hesabdari1.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Hesabdari1
{
    public partial class MainForm : Form
    {
        public int selectedId { get; set; } = -1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Initialize profiles
            var profiles = Database.GetAllProfiles();
            cmbProfile.Items.Clear();
            foreach (var profile in profiles)
            {
                cmbProfile.Items.Add(profile);
            }
            cmbProfile.DisplayMember = "Name";

            // Handle case with no profiles
            if (profiles.Length == 0)
            {
                MessageBox.Show("هیچ پروفایلی یافت نشد. لطفاً یک پروفایل جدید ایجاد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnAddProfile_Click(sender, e); // Prompt to create a profile
                if (cmbProfile.Items.Count == 0)
                {
                    Close(); // Exit if no profile is created
                    return;
                }
            }

            // Load last viewed profile from settings
            int lastProfileId = Settings.Default.LastProfileId;
            bool profileFound = false;
            foreach (Profile profile in cmbProfile.Items)
            {
                if (profile.Id == lastProfileId)
                {
                    cmbProfile.SelectedItem = profile;
                    AppContext.ChangeProfileId(lastProfileId);
                    profileFound = true;
                    break;
                }
            }

            // Fallback: Select current profile or first profile
            if (!profileFound)
            {
                if (AppContext.CurrentProfile != null)
                {
                    foreach (Profile profile in cmbProfile.Items)
                    {
                        if (profile.Id == AppContext.CurrentProfileId)
                        {
                            cmbProfile.SelectedItem = profile;
                            break;
                        }
                    }
                }
                else if (cmbProfile.Items.Count > 0)
                {
                    cmbProfile.SelectedIndex = 0;
                    AppContext.ChangeProfileId(((Profile)cmbProfile.SelectedItem).Id);
                }
            }

            // Initialize other controls
            LoadPersons();

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Save the current profile ID to settings
            Settings.Default.LastProfileId = AppContext.CurrentProfileId;
            Settings.Default.Save();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AddNewPerson addForm = new();
            addForm.FormClosed += (s, e) => LoadPersons();
            addForm.ShowDialog();
        }

        private void btnViewAccount_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedId >= 0)
            {
                // Validate person belongs to current profile
                var person = Database.GetPersonById(selectedId);
                if (person == null || person.ProfileId != AppContext.CurrentProfileId)
                {
                    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var accForm = new AccountForm(selectedId);
                accForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("لطفاً یک ردیف را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeletePerson_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedId >= 0)
            {
                // Validate person belongs to current profile
                var person = Database.GetPersonById(selectedId);
                if (person == null || person.ProfileId != AppContext.CurrentProfileId)
                {
                    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show(
                    "آیا از حذف این شخص مطمئن هستید؟",
                    "تأیید حذف",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
                    Database.DropPersonById(selectedId);
                    LoadPersons();
                }
            }
            else
            {
                MessageBox.Show("لطفاً یک ردیف را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedId >= 0)
            {
                // Validate person belongs to current profile
                var person = Database.GetPersonById(selectedId);
                if (person == null || person.ProfileId != AppContext.CurrentProfileId)
                {
                    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                AddNewPerson addNewPerson = new AddNewPerson(false, selectedId);
                addNewPerson.FormClosed += (s, e) => LoadPersons();
                addNewPerson.ShowDialog();
            }
            else
            {
                MessageBox.Show("لطفاً یک ردیف را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lstPeople_DoubleClick(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstPeople.SelectedItems.Count > 0)
            {
                var selectedItem = lstPeople.SelectedItems[0];
                if (selectedItem != null)
                {
                    int personId = ((ListBoxItem)selectedItem).Tag;
                    // Validate person belongs to current profile
                    var person = Database.GetPersonById(personId);
                    if (person == null || person.ProfileId != AppContext.CurrentProfileId)
                    {
                        MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    AddNewPerson addNewPerson = new AddNewPerson(false, personId);
                    addNewPerson.FormClosed += (s, e) => LoadPersons();
                    addNewPerson.ShowDialog();
                }
            }
        }

        private void btnDelAll_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result1 = MessageBox.Show(
                "آیا از حذف تمام اشخاص مطمئن هستید؟",
                "تأیید حذف",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (result1 == DialogResult.OK)
            {
                var result2 = MessageBox.Show(
                    "آیا از حذف تمام اشخاص مطمئن هستید؟",
                    "تأیید حذف",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question);

                if (result2 == DialogResult.OK)
                {
                    Database.WipePersons(AppContext.CurrentProfileId);
                    LoadPersons();
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {

                GlobalReport globalReport = new GlobalReport();
                globalReport.FormClosed += (s, e) => LoadPersons();
                globalReport.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در پردازش اطلاعات: {ex.Message}", "خطا",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProfile_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "نام پروفایل جدید را وارد کنید:",
                "ایجاد پروفایل جدید",
                "",
                -1,
                -1);

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("نام پروفایل نمی‌تواند خالی باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (name.Length > 50)
            {
                MessageBox.Show("نام پروفایل نمی‌تواند بیش از ۵۰ کاراکتر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check for duplicate profile name
            var profiles = Database.GetAllProfiles();
            if (profiles.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("پروفایلی با این نام قبلاً وجود دارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                cmbProfile.Enabled = false; // Prevent changes during operation
                int newProfileId = Database.CreateProfile(name, "Personal");
                profiles = Database.GetAllProfiles();
                cmbProfile.Items.Clear();
                foreach (var profile in profiles)
                {
                    cmbProfile.Items.Add(profile);
                }

                // Select the new profile
                foreach (Profile profile in cmbProfile.Items)
                {
                    if (profile.Id == newProfileId)
                    {
                        cmbProfile.SelectedItem = profile;
                        AppContext.ChangeProfileId(newProfileId);
                        LoadPersons();
                        // Save the new profile ID to settings
                        Settings.Default.LastProfileId = newProfileId;
                        Settings.Default.Save();
                        break;
                    }
                }

                MessageBox.Show("پروفایل با موفقیت ایجاد شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ایجاد پروفایل: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cmbProfile.Enabled = true;
            }
        }

        private void btnDelProfile_Click(object sender, EventArgs e)
        {
            if (cmbProfile.SelectedItem == null)
            {
                MessageBox.Show("لطفاً یک پروفایل برای حذف انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedProfile = (Profile)cmbProfile.SelectedItem;
            int id = selectedProfile.Id;

            // Prevent deleting the default profile or last profile
            var profiles = Database.GetAllProfiles();
            if (id == 1)
            {
                MessageBox.Show("نمی‌توان پروفایل پیش‌فرض را حذف کرد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (profiles.Length <= 1)
            {
                MessageBox.Show("نمی‌توان آخرین پروفایل را حذف کرد. حداقل یک پروفایل باید وجود داشته باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                $"آیا مطمئن هستید که می‌خواهید پروفایل '{selectedProfile.Name}' را حذف کنید؟ تمام اشخاص مرتبط به پروفایل پیش‌فرض منتقل خواهند شد.",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                cmbProfile.Enabled = false; // Prevent changes during operation
                bool deleted = Database.DeleteProfile(id);
                if (deleted)
                {
                    profiles = Database.GetAllProfiles();
                    cmbProfile.Items.Clear();
                    foreach (var profile in profiles)
                    {
                        cmbProfile.Items.Add(profile);
                    }

                    // Select the default profile
                    foreach (Profile profile in cmbProfile.Items)
                    {
                        if (profile.Id == 1)
                        {
                            cmbProfile.SelectedItem = profile;
                            AppContext.ChangeProfileId(1);
                            LoadPersons();
                            // Save the default profile ID to settings
                            Settings.Default.LastProfileId = 1;
                            Settings.Default.Save();
                            break;
                        }
                    }

                    MessageBox.Show("پروفایل با موفقیت حذف شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("خطا در حذف پروفایل.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف پروفایل: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cmbProfile.Enabled = true;
            }
        }

        private void cmbProfile_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProfile.SelectedItem != null)
            {
                var selectedProfile = (Profile)cmbProfile.SelectedItem;
                if (selectedProfile.Id != AppContext.CurrentProfileId)
                {
                    try
                    {
                        cmbProfile.Enabled = false; // Prevent race conditions
                        AppContext.ChangeProfileId(selectedProfile.Id);
                        LoadPersons();
                        // Save the new profile ID to settings
                        Settings.Default.LastProfileId = selectedProfile.Id;
                        Settings.Default.Save();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در تغییر پروفایل: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        cmbProfile.Enabled = true;
                    }
                }
            }
        }

        public void LoadPersons()
        {
            lstPeople.Items.Clear();
            selectedId = -1;
            Person[] persons = Database.GetPersons(AppContext.CurrentProfileId);

            foreach (Person person in persons)
            {
                if (person != null)
                {
                    lstPeople.Items.Add(new ListBoxItem { Name = person.Name, Tag = person.Id });
                }
            }
        }

        private void lstPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPeople.SelectedItems.Count > 0)
            {
                var selecteditem = lstPeople.SelectedItems[0];
                if (selecteditem != null)
                {
                    selectedId = ((ListBoxItem)selecteditem).Tag;
                }
            }
        }

        public class ListBoxItem
        {
            public string Name { get; set; }
            public int Tag { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "SQLite Database|*.db",
                Title = "بازگردانی نسخه پشتیبان"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var result = MessageBox.Show(
                    "بازگردانی نسخه پشتیبان اطلاعات فعلی را جایگزین می‌کند. آیا مطمئن هستید؟",
                    "تأیید بازگردانی",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string dbPath = "data.db"; // Application's database path
                        string backupPath = openFileDialog.FileName;


                        // Get absolute paths for comparison
                        string currentDbFullPath = Path.GetFullPath(dbPath);
                        string selectedBackupFullPath = Path.GetFullPath(backupPath);

                        // Prevent using application's active DB as backup
                        if (string.Equals(currentDbFullPath, selectedBackupFullPath, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show(
                                "انتخاب فایل پایگاه داده فعلی به عنوان نسخه پشتیبان مجاز نیست.",
                                "خطا",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }

                        // Validate backup file by attempting to open it
                        using (var testConn = new SqliteConnection($"Data Source={backupPath}"))
                        {
                            testConn.Open(); // Throws if file is not a valid SQLite database
                        }

                        // Close any open connections to data.db (assumes Database class manages connections)
                        // Note: If Database.GetConnection() caches connections, ensure they're disposed
                        try
                        {
                            // Copy backup file to data.db
                            File.Copy(backupPath, dbPath, true);
                        }
                        catch (IOException ex)
                        {
                            MessageBox.Show($"خطا در کپی فایل پایگاه داده: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Verify restored database
                        try
                        {
                            using (var conn = Database.GetConnection())
                            {
                                conn.Open(); // Ensure data.db is accessible
                            }
                        }
                        catch (SqliteException ex)
                        {
                            MessageBox.Show($"فایل بازگردانی شده نامعتبر است: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Reload last profile and persons
                        AppContext.ChangeProfileId(1);
                        LoadPersons();

                        MessageBox.Show(
                            "نسخه پشتیبان با موفقیت بازگردانی شد. برنامه برای اعمال تغییرات مجدداً راه‌اندازی می‌شود.",
                            "موفقیت",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        try
                        {
                            // Attempt to restart the application
                            Application.Restart();
                        }
                        catch (Exception ex)
                        {
                            // Fallback to exit if restart fails
                            MessageBox.Show(
                                $"خطا در راه‌اندازی مجدد برنامه: {ex.Message}. لطفاً برنامه را به‌صورت دستی باز کنید.",
                                "خطا",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            Application.Exit();
                        }
                    }
                    catch (SqliteException ex)
                    {
                        MessageBox.Show($"خطا در بررسی فایل پشتیبان: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در بازگردانی نسخه پشتیبان: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "SQLite Database|*.db",
                Title = "ذخیره نسخه پشتیبان",
                FileName = $"Hesabdari1_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string dbPath = "data.db"; // Replace with actual path
                    File.Copy(dbPath, saveFileDialog.FileName, true);
                    MessageBox.Show("نسخه پشتیبان با موفقیت ایجاد شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطا در ایجاد نسخه پشتیبان: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBankManage_Click(object sender, EventArgs e)
        {

        }
    }

    public static class AppContext
    {
        private static readonly object _profileLock = new();
        private static int _currentProfileId = 1;
        private static Profile _currentProfile = null;

        public static event Action<Profile> ProfileChanged;

        static AppContext()
        {
            lock (_profileLock)
            {
                _currentProfile = Database.GetProfileById(_currentProfileId);
                if (_currentProfile == null)
                {
                    Console.WriteLine("Warning: Default profile (ID=1) not found in database.");
                }
            }
        }

        public static int CurrentProfileId
        {
            get { lock (_profileLock) return _currentProfileId; }
        }

        public static Profile CurrentProfile
        {
            get { lock (_profileLock) return _currentProfile; }
        }

        public static void ChangeProfileId(int newId)
        {
            lock (_profileLock)
            {
                if (_currentProfileId == newId) return;

                try
                {
                    var newProfile = Database.GetProfileById(newId);
                    if (newProfile == null)
                    {
                        throw new ArgumentException($"Profile with ID {newId} does not exist.");
                    }

                    _currentProfileId = newId;
                    _currentProfile = newProfile;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error changing profile: {ex.Message}");
                    throw;
                }
            }

            ProfileChanged?.Invoke(CurrentProfile);
        }
    }
}