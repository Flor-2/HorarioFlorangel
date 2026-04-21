using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace HorarioFlorangel.Components.Pages
{
    partial class Horario
    {
        TimeOnly _timeStarted = new TimeOnly(7, 45);
        TimeOnly _timeEnd = new TimeOnly(22, 00);
        bool created { get; set; }
        private List<Models.Horario> _listadoConTodo { get; set; } = new List<Models.Horario>();

        private List<Models.Horario> _listHorario { get; set; } = new List<Models.Horario>();
        private Models.Horario _horarioConsulta { get; set; } = new Models.Horario();

        private Models.Horario _horario { get; set; } = new Models.Horario();

        private string _httpApi = "api/Horarios";
        private string _httpBase = "Api";

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            _ = GetAll();
        }

        public async Task GetAll()
        {
            using (var client = _http.CreateClient(_httpBase))
            {
                using (var result = await client.GetAsync(_httpApi))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Horario>>(content);

                        if (content2 != null)
                        {
                            _listadoConTodo = content2;
                            StateHasChanged();
                        }
                    }
                }
            }
        }

        public async Task GetById(long _model)
        {
           var c = _listHorario.Where(h => h.Id == _model).FirstOrDefault();

            if (c == null)
                return;

            _horario = c;
        }

        public void Consulta()
        {
            if (_listadoConTodo == null || _listadoConTodo.Count == 0)
                return;

            var a = _listadoConTodo.Where(h => h.Periodo == _horarioConsulta.Periodo &&
            h.Año == _horarioConsulta.Año &&
            h.IdNivelEducativo == _horarioConsulta.IdNivelEducativo &&
            h.IdDocente == _horarioConsulta.IdDocente).ToList();

            _listHorario = a;
        }

        public async Task Send()
        {
            using (var client = _http.CreateClient(_httpBase))
            {

                if (created)
                {
                    using (var result = await client.PostAsJsonAsync(_httpApi, JsonSerializer.Serialize(_horario)))
                    {
                        if (result.IsSuccessStatusCode)
                        {
                            await GetAll();
                            _horario = new Models.Horario();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync(_httpApi, JsonSerializer.Serialize(_horario)))
                    {
                        if (result.IsSuccessStatusCode)
                        {
                            await GetAll();
                            _horario = new Models.Horario();
                            StateHasChanged();

                        }
                    }
                }
            }
        }

        public async Task Delete(Models.Horario _model)
        {
            using (var client = _http.CreateClient(_httpBase))
            {

                using (var result = await client.DeleteAsync(_httpApi + $"/{_horario.Id}"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        await GetAll();
                        _horario = new Models.Horario();
                        StateHasChanged();
                    }
                }
            }
        }
    }
}
