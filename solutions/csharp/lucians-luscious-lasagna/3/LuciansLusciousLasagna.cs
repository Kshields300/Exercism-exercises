class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() => 40;

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int pintMinutesPassed){
        return ExpectedMinutesInOven() - pintMinutesPassed;
    }

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int pintLayers){
        return pintLayers * 2;
    }
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int pintLayers, int pintMinutesPassed){
        return PreparationTimeInMinutes(pintLayers) + pintMinutesPassed;
    }
}
