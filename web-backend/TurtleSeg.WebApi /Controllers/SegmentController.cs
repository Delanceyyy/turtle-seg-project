using Microsoft.AspNetCore.Mvc;

namespace TurtleSeg.WebApi.Controllers;

[ApiController]
[Route("api/segment")]
public class SegmentController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public SegmentController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpPost]
    public async Task<IActionResult> SegmentImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        // 构造 multipart/form-data
        using var content = new MultipartFormDataContent();
        using var fileStream = file.OpenReadStream();

        content.Add(
            new StreamContent(fileStream),
            "file",
            file.FileName
        );

        // 调用 Python 模型服务
        var response = await _httpClient.PostAsync(
            "http://localhost:9000/segment",
            content
        );

        var result = await response.Content.ReadAsStringAsync();

        return Content(result, "application/json");
    }
}