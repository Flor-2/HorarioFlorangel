using System.Text.Json;

namespace HorarioFlorangel.Components.Pages
{
    partial class Especialidad
    {
        private List<Models.Especialidad>? _listEspecialidad { get; set; }
        private Models.Especialidad _Especialidad { get; set; } = new Models.Especialidad();
        private bool _create;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            _ = GetAll();
        }

        public async Task GetAll()
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.GetAsync("api/Especialidads"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Especialidad>>(content);

                        if (content2 != null)
                        {
                            _listEspecialidad = content2;
                            StateHasChanged();
                        }
                    }
                }
            }
        }

        public void GetById(long id)
        {
            try
            {
                if (_listEspecialidad == null)
                    return;

                var obj = _listEspecialidad.Where(a => a.Id == id).FirstOrDefault();

                if (obj != null)
                {
                    _Especialidad = obj;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task Send()
        {
            using (var client = _http.CreateClient("Api"))
            {
                if (_create)
                {
                    using (var result = await client.PostAsJsonAsync("api/Especialidads", _Especialidad))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            _Especialidad = new Models.Especialidad();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync($"api/Especialidads/{_Especialidad.Id}", _Especialidad))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            StateHasChanged();

                        }
                    }
                }
            }
        }

        public async Task Delete(Models.Especialidad model)
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.DeleteAsync($"api/Especialidads/{model.Id}"))
                {
                    if (result.IsSuccessStatusCode)
                    {

                        await GetAll();
                        StateHasChanged();

                    }
                }
            }
        }
    }
}
