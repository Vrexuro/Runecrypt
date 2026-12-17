namespace Runecrypt.Core
{
    // Lewati dengan sekali tekan (spec M5c-2 §6): hanya tekanan baru yang dimulai setelah jeda pengaman.
    public class SkipGate
    {
        readonly float guard;
        float elapsed;
        bool held = true; // tombol yang memilih START mungkin masih tertekan

        public SkipGate(float guard) { this.guard = guard; }

        public bool Tick(float dt, bool down)
        {
            elapsed += dt;
            bool pressed = down && !held;
            held = down;
            return pressed && elapsed >= guard;
        }
    }
}
