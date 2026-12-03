
using System;
using RamirezPabloVeterinariaMAUI.Clase;
using RamirezPabloVeterinariaMAUI.Data;

namespace RamirezPabloVeterinariaMAUI
{
    public partial class MainPage : ContentPage
    {
        Veterinaria veterinaria;

        public MainPage()
        {
            InitializeComponent();

            veterinaria = new Veterinaria("veterinaria.db");
            veterinaria.CrearTablas();

            CargarDuenos();
        }

        private void CargarDuenos()
        {
            DuenosCollectionView.ItemsSource = veterinaria.LeerDuenos();
        }

        private void LimpiarCampos()
        {
            DuenosCollectionView.SelectedItem = null;

            IdEntry.Text = "";
            NombreEntry.Text = "";
            TelefonoEntry.Text = "";
            DireccionEntry.Text = "";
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
                if (string.IsNullOrWhiteSpace(NombreEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre del dueño",
                        "OK");
                    return;
                }

                Dueno nuevoDueno = veterinaria.InsertarDueno(new Dueno
                {
                    Nombre = NombreEntry.Text.Trim(),
                    Telefono = TelefonoEntry.Text ?? "",
                    Direccion = DireccionEntry.Text ?? ""
                });

                IdEntry.Text = nuevoDueno.Id.ToString();

                CargarDuenos();

                await DisplayAlertAsync(
                    "Información",
                    "Dueño insertado correctamente",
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
                CargarDuenos();

                await DisplayAlertAsync(
                    "Información",
                    "Dueños cargados correctamente",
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
                        "Seleccione un dueño de la lista",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombreEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre del dueño",
                        "OK");
                    return;
                }

                bool actualizado = veterinaria.ActualizarDueno(new Dueno
                {
                    Id = id,
                    Nombre = NombreEntry.Text.Trim(),
                    Telefono = TelefonoEntry.Text ?? "",
                    Direccion = DireccionEntry.Text ?? ""
                });

                if (actualizado)
                {
                    CargarDuenos();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Dueño actualizado correctamente",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Dueño no encontrado",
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
                        "Seleccione un dueño de la lista",
                        "OK");
                    return;
                }

                Dueno? dueno = veterinaria.LeerDuenoPorId(id);

                if (dueno == null)
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Dueño no encontrado",
                        "OK");
                    return;
                }

                bool confirmar = await DisplayAlertAsync(
                    "Confirmar eliminación",
                    "¿Está seguro de eliminar a " + dueno.Nombre +
                    " y todas sus mascotas? Esta acción no se puede deshacer.",
                    "Sí, eliminar",
                    "Cancelar");

                if (!confirmar)
                {
                    return;
                }

                bool eliminado = veterinaria.EliminarDueno(id);

                if (eliminado)
                {
                    LimpiarCampos();
                    CargarDuenos();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Dueño y sus mascotas eliminados correctamente",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Dueño no encontrado",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al eliminar: " + ex.Message,
                    "OK");
            }
        }

        private void DuenosCollectionView_SelectionChanged(
            object? sender,
            SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                Dueno? dueno = e.CurrentSelection[0] as Dueno;

                if (dueno != null)
                {
                    IdEntry.Text = dueno.Id.ToString();
                    NombreEntry.Text = dueno.Nombre;
                    TelefonoEntry.Text = dueno.Telefono;
                    DireccionEntry.Text = dueno.Direccion;
                }
            }
        }

        private async void cmdMascotas_Clicked(object? sender, EventArgs e)
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync(
                    "Error",
                    "Seleccione un dueño de la lista",
                    "OK");
                return;
            }

            Dueno? dueno = veterinaria.LeerDuenoPorId(id);

            if (dueno == null)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Dueño no encontrado",
                    "OK");
                return;
            }

            await Navigation.PushAsync(
                new MascotasPage(dueno.Id, dueno.Nombre));
        }
    }
}
