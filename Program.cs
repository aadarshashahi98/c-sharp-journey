public interface IAnimal {
    void MakeSound();
}

public void MakeAnimalSound(IAnimal animal) {
    animal.makeSound();
}