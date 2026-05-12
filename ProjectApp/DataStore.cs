using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ProjectApp
{
    /// <summary>
    /// Simple in-memory data store that persists credentials to a JSON file.
    /// </summary>
    public static class DataStore
    {
        private static readonly string FileName = "credentials.json";
        private static readonly string FilePath;

        public static BindingList<Credential> Credentials { get; } = new BindingList<Credential>();

        static DataStore()
        {
            FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

            LoadFromFile();

            Credentials.ListChanged += Credentials_ListChanged;

            foreach (var item in Credentials.ToList())
                AttachItemPropertyChanged(item);
        }

        private static void Credentials_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.ListChangedType == ListChangedType.ItemAdded && e.NewIndex >= 0 && e.NewIndex < Credentials.Count)
            {
                var added = Credentials[e.NewIndex];
                AttachItemPropertyChanged(added);
            }

            if (e.ListChangedType == ListChangedType.Reset)
            {
                foreach (var it in Credentials.ToList())
                    AttachItemPropertyChanged(it);
            }

            SaveToFile();
        }

        private static void AttachItemPropertyChanged(Credential item)
        {
            if (item is INotifyPropertyChanged npc)
            {
                npc.PropertyChanged -= Item_PropertyChanged;
                npc.PropertyChanged += Item_PropertyChanged;
            }
        }

        private static void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveToFile();
        }

        private static void LoadFromFile()
        {
            try
            {
                if (!File.Exists(FilePath)) return;

                var json = File.ReadAllText(FilePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return;

                var list = JsonSerializer.Deserialize<List<Credential>>(json);

                if (list == null) return;

                Credentials.Clear();
                foreach (var cred in list)
                    Credentials.Add(cred);
            }
            catch { }
        }

        private static void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(Credentials.ToList(), new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(FilePath, json, Encoding.UTF8);
            }
            catch { }
        }
    }
}