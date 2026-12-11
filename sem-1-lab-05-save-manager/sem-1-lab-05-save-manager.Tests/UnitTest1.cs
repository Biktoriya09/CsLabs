using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using Sem1Lab05;

namespace Sem1Lab05Tests
{
    [TestFixture]
    public class ExampleTests
    {
        private string _tempDir;

        [SetUp]
        public void Setup()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "Sem1Lab05Tests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        // ==================== FindByName ====================

        [Test]
        public void FindByName_ShouldReturnEntry_WhenNameMatchesExactly()
        {
            var entries = new List<SaveEntry> { new SaveEntry { Name = "AutoSave", File = "autosave.json" } };
            SaveEntry result = Program.FindByName(entries, "AutoSave");
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void FindByName_ShouldIgnoreCase()
        {
            var entries = new List<SaveEntry> { new SaveEntry { Name = "AutoSave", File = "autosave.json" } };
            SaveEntry result = Program.FindByName(entries, "autosave");
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void FindByName_ShouldReturnNull_WhenNotFound()
        {
            var entries = new List<SaveEntry> { new SaveEntry { Name = "AutoSave" } };
            SaveEntry result = Program.FindByName(entries, "nonexistent");
            Assert.That(result, Is.Null);
        }

        // ==================== LoadIndex & SaveIndex ====================

        [Test]
        public void SaveIndex_And_LoadIndex_ShouldWorkTogether()
        {
            string indexPath = Path.Combine(_tempDir, "index.json");
            var entries = new List<SaveEntry>
            {
                new SaveEntry { Name = "Auto", File = "autosave.json", UpdatedAt = "2025-04-25T14:30:00" }
            };

            Program.SaveIndex(indexPath, entries);
            Assert.That(File.Exists(indexPath), Is.True);

            List<SaveEntry> loaded = Program.LoadIndex(indexPath);
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded.Count, Is.EqualTo(1));
            Assert.That(loaded[0].Name, Is.EqualTo("Auto"));
        }

        [Test]
        public void LoadIndex_ShouldReturnNull_WhenFileMissing()
        {
            string indexPath = Path.Combine(_tempDir, "missing.json");
            List<SaveEntry> result = Program.LoadIndex(indexPath);
            Assert.That(result, Is.Null);
        }

        // ==================== LoadSave & SaveGame ====================

        [Test]
        public void SaveGame_And_LoadSave_ShouldWorkTogether()
        {
            string savesDir = Path.Combine(_tempDir, "saves");
            Directory.CreateDirectory(savesDir);
            var entry = new SaveEntry { Name = "Auto", File = "autosave.json" };
            var save = new SaveData
            {
                Character = "Герой",
                Map = "Пещера",
                Position = new Position { X = 5, Y = 7 },
                Health = 50,
                Inventory = new List<string> { "лук" }
            };

            Program.SaveGame(savesDir, entry, save);

            SaveData loaded = Program.LoadSave(savesDir, entry);
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded.Character, Is.EqualTo("Герой"));
            Assert.That(loaded.Position.X, Is.EqualTo(5));
            Assert.That(loaded.Inventory, Contains.Item("лук"));
        }

        [Test]
        public void LoadSave_ShouldReturnNull_WhenFileMissing()
        {
            string savesDir = Path.Combine(_tempDir, "saves");
            Directory.CreateDirectory(savesDir);
            var entry = new SaveEntry { Name = "Auto", File = "autosave.json" };

            SaveData result = Program.LoadSave(savesDir, entry);
            Assert.That(result, Is.Null);
        }

        // ==================== Backup ====================

        [Test]
        public void CreateBackup_ShouldCopyFileToBackups()
        {
            string savesDir = Path.Combine(_tempDir, "saves");
            string backupsDir = Path.Combine(_tempDir, "backups");
            Directory.CreateDirectory(savesDir);
            var entry = new SaveEntry { Name = "Auto", File = "autosave.json" };
            File.WriteAllText(Path.Combine(savesDir, entry.File), "данные");

            Program.CreateBackup(savesDir, backupsDir, entry);

            string backupPath = Path.Combine(backupsDir, entry.File);
            Assert.That(File.Exists(backupPath), Is.True);
            Assert.That(File.ReadAllText(backupPath), Is.EqualTo("данные"));
        }

        [Test]
        public void RestoreBackup_ShouldCopyBackupToSaves()
        {
            string savesDir = Path.Combine(_tempDir, "saves");
            string backupsDir = Path.Combine(_tempDir, "backups");
            Directory.CreateDirectory(savesDir);
            Directory.CreateDirectory(backupsDir);
            var entry = new SaveEntry { Name = "Auto", File = "autosave.json" };
            File.WriteAllText(Path.Combine(savesDir, entry.File), "испорченные данные");
            File.WriteAllText(Path.Combine(backupsDir, entry.File), "правильные данные");

            Program.RestoreBackup(savesDir, backupsDir, entry);

            string targetPath = Path.Combine(savesDir, entry.File);
            Assert.That(File.ReadAllText(targetPath), Is.EqualTo("правильные данные"));
        }

        // ==================== DeleteSave ====================

        [Test]
        public void DeleteSave_ShouldRemoveFileAndIndexEntry()
        {
            string savesDir = Path.Combine(_tempDir, "saves");
            string indexPath = Path.Combine(_tempDir, "index.json");
            Directory.CreateDirectory(savesDir);
            var entry = new SaveEntry { Name = "Auto", File = "autosave.json" };
            var entries = new List<SaveEntry> { entry };
            File.WriteAllText(Path.Combine(savesDir, entry.File), "данные");
            Program.SaveIndex(indexPath, entries);

            Program.DeleteSave(savesDir, indexPath, entries, entry);

            Assert.That(File.Exists(Path.Combine(savesDir, entry.File)), Is.False);
            List<SaveEntry> loadedIndex = Program.LoadIndex(indexPath);
            Assert.That(loadedIndex, Is.Not.Null);
            Assert.That(loadedIndex.Count, Is.EqualTo(0));
        }
    }
}
