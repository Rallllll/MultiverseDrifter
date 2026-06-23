public interface IDamageable
{
    // Bất kỳ kịch bản nào dùng Interface này đều bắt buộc phải có hàm TakeDamage
    void TakeDamage(float amount);
}