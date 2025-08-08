using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Command;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    internal class MainViewModel
    {
        public ObservableCollection<Student> Students { get; set; }

        public MainViewModel()
        {
            this.Students = new ObservableCollection<Student>();

            AddStudentCommand = new RelayCommand(AddStudent);
            RemoveLastStudentCommand = new RelayCommand(RemoveLastStudent);

            this.InitializeData();
        }

        private void InitializeData()
        {
            //données par défaut, mais pourrait venir d'un model tierce (api)
            this.Students.Add(new Student("Mark", "Allain"));
            this.Students.Add(new Student("Allen", "Brown"));
            this.Students.Add(new Student("Linda", "Hamerski"));
        }


        ///Commands
        
        public ICommand AddStudentCommand { get; set; }

        private void AddStudent(object? parameter)
        {
            this.Students.Add(new Student("John", "Doe"));
        }

        public ICommand RemoveLastStudentCommand { get; set; }

        private void RemoveLastStudent(object? parameter)
        {
            this.Students.Remove(this.Students.Last());
        }

    }
}
