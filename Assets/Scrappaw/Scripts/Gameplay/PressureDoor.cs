using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>The great door at the end of the vestibule. It stays shut: behind it lies the institute, a map of its own one day.</summary>
    public class PressureDoor : MapInteractable
    {
        public override string GetPrompt(PlayerController p) => "[Khóa] Cửa Áp Suất K-09 — cần Ổ Đĩa Xác Thực, chưa tìm thấy";
        public override bool CanInteract(PlayerController p) => false;
        public override void Interact(PlayerController p) { }
    }
}
