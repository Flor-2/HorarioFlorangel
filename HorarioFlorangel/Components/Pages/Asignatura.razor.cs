using System.Text.Json;

namespace HorarioFlorangel.Components.Pages
{
    partial class Asignatura
    {
        private List<Models.Asignatura>? _listAsignatura { get; set; }
        private List<Models.Especialidad>? _listEspecidalidad { get; set; }
        private Models.Asignatura _Asignatura { get; set; } = new Models.Asignatura();
        private bool _create;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            _ = GetAll();
            _ = GetEspecialidad();
        }

        public async Task GetAll()
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.GetAsync("api/Asignaturas"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Asignatura>>(content);

                        if (content2 != null)
                        {
                            _listAsignatura = content2;
                            StateHasChanged();
                        }
                    }
                }
            }
        }

        public async Task GetEspecialidad()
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
                            _listEspecidalidad = content2;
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
                if (_listAsignatura == null)
                    return;

                var obj = _listAsignatura.Where(a => a.Id == id).FirstOrDefault();

                if (obj != null)
                {
                    _Asignatura = obj;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task Send()
        {
            if (_listAsignatura != null)
            {
                var a = _listEspecidalidad?.Where(a => a.Id == _Asignatura.IdEspecialidad).FirstOrDefault();

                if(a != null)
                {
                    _Asignatura.IdEspecialidadNavigation = a;
                }
            }

            using (var client = _http.CreateClient("Api"))
            {
                if (_create)
                {
                    using (var result = await client.PostAsJsonAsync("api/Asignaturas",  JsonSerializer.Serialize(_Asignatura)))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            _Asignatura = new Models.Asignatura();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync($"api/Asignaturas/{_Asignatura.Id}", JsonSerializer.Serialize(_Asignatura)))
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

        public async Task Delete(Models.Asignatura model)
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.DeleteAsync($"api/Asignaturas/{model.Id}"))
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
