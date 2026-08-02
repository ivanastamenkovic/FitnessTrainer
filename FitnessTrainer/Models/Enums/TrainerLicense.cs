using System.ComponentModel;

namespace FitnessTrainer.Models.Enums
{
    public enum TrainerLicense
    {
        [Description("ACE - American Council on Exercise")]
        ACE,

        [Description("NASM - National Academy of Sports Medicine")]
        NASM,

        [Description("ISSA - International Sports Sciences Association")]
        ISSA,

        [Description("NSCA - National Strength and Conditioning Association")]
        NSCA,

        [Description("ACSM - American College of Sports Medicine")]
        ACSM,

        [Description("CrossFit Level 1 Trainer")]
        CrossFitLevel1,

        [Description("Yoga Alliance Certified Instructor")]
        YogaAlliance,

        [Description("Pilates Certified Instructor")]
        PilatesCertification
    }
}
