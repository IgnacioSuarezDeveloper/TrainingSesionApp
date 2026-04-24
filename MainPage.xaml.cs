
using System;
using System.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace TrainingSesionApp
{
    public enum ExercisesMenu
    {
        Banca,
        Sentadilla,
        Dominadas
    }

    public partial class MainPage : ContentPage
    {
        ObservableCollection<Exercise> exerciseList;

        public ICommand OnExerciseLongPressedCommand { get; }
        public ICommand OnSetLongPressedCommand { get; }

        public MainPage()
        {
            InitializeComponent();
            exerciseList = new ObservableCollection<Exercise>();
            ExerciseListLabel.ItemsSource = exerciseList;

            OnExerciseLongPressedCommand = new Command<object>(async obj =>
            {
                var exercise = obj as Exercise;
                if (exercise == null)
                    return;

                bool confirmar = await DisplayAlert("Eliminar ejercicio",
                    $"¿Deseas eliminar el ejercicio \"{exercise.Name}\"?",
                    "Sí", "No");

                if (confirmar)
                {
                    exerciseList.Remove(exercise);
                }
            });

            OnSetLongPressedCommand = new Command<object>(async obj =>
            {
                var set = obj as Set;
                if (set == null)
                    return;

                bool confirmar = await DisplayAlert("Eliminar set",
                    $"¿Deseas eliminar el Set {set.nSet} ({set.reps} reps)?",
                    "Sí", "No");

                if (!confirmar)
                    return;

                var exercise = exerciseList.FirstOrDefault(ex => ex.sets.Contains(set));

                if (exercise != null)
                {
                    exercise.sets.Remove(set);
                }
            });
        }

        public async void AddExercise(object sender, EventArgs e)
        {
            string[] opciones = Enum.GetNames(typeof(ExercisesMenu));

            string seleccion = await DisplayActionSheet(
                "Selecciona ejercicio",
                "Cancelar",
                null,
                opciones);

            if (seleccion == "Cancelar" || string.IsNullOrEmpty(seleccion))
                return;

            var tipo = (ExercisesMenu)Enum.Parse(typeof(ExercisesMenu), seleccion);

            var ex = new Exercise(tipo);
            Debug.WriteLine($"[DEBUG] Añadido exercise.Name = '{ex.Name}'");
            exerciseList.Add(ex);
        }

        public void OnExerciseTapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            var exercise = label.BindingContext as Exercise;

            int numero = exercise.sets.Count + 1;

            exercise.sets.Add(new Set(10, numero));
        }

        public async void OnExerciseDeleteTapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            var exercise = label?.BindingContext as Exercise;

            if (exercise == null)
                return;

            bool confirmar = await DisplayAlert("Eliminar ejercicio",
                $"¿Deseas eliminar el ejercicio \"{exercise.Name}\"?",
                "Sí", "No");

            if (confirmar)
            {
                exerciseList.Remove(exercise);
            }
        }

        public void OnAddSetClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var exercise = button.BindingContext as Exercise;

            int numero = exercise.sets.Count + 1;

            exercise.sets.Add(new Set(10, numero));
        }

        public async void OnSetTapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            var set = label.BindingContext as Set;

            string result = await DisplayPromptAsync(
                "Editar reps",
                $"Set {set.nSet}",
                initialValue: set.reps.ToString(),
                keyboard: Keyboard.Numeric);

            if (int.TryParse(result, out int nuevas))
            {
                set.reps = nuevas;

                ExerciseListLabel.ItemsSource = null;
                ExerciseListLabel.ItemsSource = exerciseList;
            }
        }

        public async void OnSetDeleteTapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            var set = label?.BindingContext as Set;

            if (set == null)
                return;

            bool confirmar = await DisplayAlert("Eliminar set",
                $"¿Deseas eliminar el Set {set.nSet} ({set.reps} reps)?",
                "Sí", "No");

            if (!confirmar)
                return;

            var exercise = exerciseList.FirstOrDefault(ex => ex.sets.Contains(set));

            if (exercise != null)
            {
                exercise.sets.Remove(set);
            }
        }

        public void OnDeleteExercise(object sender, EventArgs e)
        {
            var swipe = sender as SwipeItem;
            var exercise = swipe.BindingContext as Exercise;

            exerciseList.Remove(exercise);
        }

        public void OnDeleteSet(object sender, EventArgs e)
        {
            var swipe = sender as SwipeItem;
            var set = swipe.BindingContext as Set;

            var exercise = exerciseList.FirstOrDefault(e => e.sets.Contains(set));

            if (exercise != null)
            {
                exercise.sets.Remove(set);
            }
        }
    }
}