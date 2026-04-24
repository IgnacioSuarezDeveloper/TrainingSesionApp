using System;
using System.Collections.ObjectModel;

namespace TrainingSesionApp
{
    internal class Exercise
    {
        public string Name { get; set; }
        public ObservableCollection<Set> sets { get; set; } = new ObservableCollection<Set>();

        public Exercise(ExercisesMenu tipo)
        {
            Name = tipo.ToString();
        }
    }
}
