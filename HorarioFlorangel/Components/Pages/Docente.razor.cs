using System.Text.Json;

namespace HorarioFlorangel.Components.Pages
{
    partial class Docente
    {
        private List<Models.Docente>? _listDocente { get; set; }
        private Models.Docente _Docente { get; set; } = new Models.Docente();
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
                using (var result = await client.GetAsync("api/Docentes"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Docente>>(content);

                        if (content2 != null)
                        {
                            _listDocente = content2;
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
                if (_listDocente == null)
                    return;

                var obj = _listDocente.Where(a => a.Id == id).FirstOrDefault();

                if (obj != null)
                {
                    _Docente = obj;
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
                    using (var result = await client.PostAsJsonAsync("api/Docentes", _Docente))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            _Docente = new Models.Docente();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync($"api/Docentes/{_Docente.Id}", _Docente))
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

        public async Task Delete(Models.Docente model)
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.DeleteAsync($"api/Docentes/{model.Id}"))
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
