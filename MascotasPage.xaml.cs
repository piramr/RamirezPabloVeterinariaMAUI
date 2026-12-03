
using System;
using RamirezPabloVeterinariaMAUI.Clase;
using RamirezPabloVeterinariaMAUI.Data;

namespace RamirezPabloVeterinariaMAUI
{
    public partial class MascotasPage : ContentPage
    {
        Veterinaria veterinaria;
        int duenoId;

        public MascotasPage(int id, string nombreDueno)
        {
            InitializeComponent();

            duenoId = id;
            DuenoLabel.Text = "Mascotas de: " + nombreDueno;

            veterinaria = new Veterinaria("veterinaria.db");
            veterinaria.CrearTablas();

            CargarMascotas();
        }

        private void CargarMascotas()
        {
            MascotasCollectionView.ItemsSource =
                veterinaria.LeerMascotasPorDueno(duenoId);
        }

        private void LimpiarCampos()
        {
            MascotasCollectionView.SelectedItem = null;

            IdEntry.Text = "";
            NombreEntry.Text = "";
            EspecieEntry.Text = "";
            EdadEntry.Text = "";
        }

        private void cmdLimpiar_Clicked(object? sender, EventArgs e)
        {
            LimpiarCampos();
            NombreEntry.Focus();
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                    string.IsNullOrWhiteSpace(EspecieEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre y la especie",
                        "OK");
                    return;
                }

                if (!int.TryParse(EdadEntry.Text, out int edad) ||
                    edad < 0)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese una edad válida",
                        "OK");
                    return;
                }

                Mascota nuevaMascota = veterinaria.InsertarMascota(
                    new Mascota
                    {
                        Nombre = NombreEntry.Text.Trim(),
                        Especie = EspecieEntry.Text.Trim(),
                        Edad = edad,
                        DuenoId = duenoId
                    });

                IdEntry.Text = nuevaMascota.Id.ToString();

                CargarMascotas();

                await DisplayAlertAsync(
                    "Información",
                    "Mascota insertada correctamente",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al insertar: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                CargarMascotas();

                await DisplayAlertAsync(
                    "Información",
                    "Mascotas cargadas correctamente",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al leer: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione una mascota de la lista",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                    string.IsNullOrWhiteSpace(EspecieEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre y la especie",
                        "OK");
                    return;
                }

                if (!int.TryParse(EdadEntry.Text, out int edad) ||
                    edad < 0)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese una edad válida",
                        "OK");
                    return;
                }

                Mascota? mascotaActual =
                    veterinaria.LeerMascotaPorId(id);

                if (mascotaActual == null ||
                    mascotaActual.DuenoId != duenoId)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Mascota no encontrada para este dueño",
                        "OK");
                    return;
                }

                bool actualizado = veterinaria.ActualizarMascota(
                    new Mascota
                    {
                        Id = id,
                        Nombre = NombreEntry.Text.Trim(),
                        Especie = EspecieEntry.Text.Trim(),
                        Edad = edad,
                        DuenoId = duenoId
                    });

                if (actualizado)
                {
                    CargarMascotas();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Mascota actualizada correctamente",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Mascota no encontrada",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al actualizar: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione una mascota de la lista",
                        "OK");
                    return;
                }

                Mascota? mascota = veterinaria.LeerMascotaPorId(id);

                if (mascota == null || mascota.DuenoId != duenoId)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Mascota no encontrada para este dueño",
                        "OK");
                    return;
                }

                bool eliminado = veterinaria.EliminarMascota(id);

                if (eliminado)
                {
                    LimpiarCampos();
                    CargarMascotas();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Mascota eliminada correctamente",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Mascota no encontrada",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al borrar: " + ex.Message,
                    "OK");
            }
        }

        private void MascotasCollectionView_SelectionChanged(
            object? sender,
            SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                Mascota? mascota = e.CurrentSelection[0] as Mascota;

                if (mascota != null)
                {
                    IdEntry.Text = mascota.Id.ToString();
                    NombreEntry.Text = mascota.Nombre;
                    EspecieEntry.Text = mascota.Especie;
                    EdadEntry.Text = mascota.Edad.ToString();
                }
            }
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
