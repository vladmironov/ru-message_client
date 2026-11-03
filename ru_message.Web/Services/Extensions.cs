using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace ru_message.Web.Services;

public class ImagePreviewService : IImagePreviewService
{
    private readonly IJSRuntime _js;

    public ImagePreviewService(IJSRuntime js) => _js = js;

    public ValueTask ShowPreviewAsync(InputFile input, ElementReference img)
        => _js.InvokeVoidAsync("imagePreview.preview", input.Element, img); 

    public ValueTask ClearPreviewAsync(ElementReference img)
        => _js.InvokeVoidAsync("imagePreview.clear", img);
}