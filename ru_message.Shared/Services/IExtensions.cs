using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

public interface IImagePreviewService
{
    ValueTask ShowPreviewAsync(InputFile input, ElementReference img);
    ValueTask ClearPreviewAsync(ElementReference img);
}
