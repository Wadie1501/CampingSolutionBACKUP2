using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using WrapperAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WrapperAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnifiedController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public UnifiedController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet("overnachtingen")]
        public async Task<IActionResult> GetOvernachtingen()
        {
            var unified = new List<OvernachtingDto>();

            try
            {
                var campingData = await _httpClient.GetFromJsonAsync<List<CampingReserveringDto>>(
                    "https://localhost:7075/api/Reservering"
                ) ?? new List<CampingReserveringDto>();

                foreach (var c in campingData)
                {
                    unified.Add(new OvernachtingDto
                    {
                        Naam = c.Naam,
                        Email = c.Email,
                        StartDatum = c.AankomstDatum,
                        EindDatum = c.VertrekDatum,
                        Type = "Camping"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Wrapper error: " + ex.Message);
            }

            return Ok(unified);
        }
    }
}