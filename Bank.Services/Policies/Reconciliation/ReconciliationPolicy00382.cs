using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00382
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 667508m && amount < 682905m && dailyTotal >= 4435849m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-000: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 297184m && amount < 550578m && dailyTotal >= 7593405m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-001: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 741594m && amount < 906402m && dailyTotal >= 6974779m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-002: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 146598m && amount < 386222m && dailyTotal >= 7516700m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-003: fee exception; indicative fee 8.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 223053m && amount < 585207m && dailyTotal >= 3466496m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-004: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 420497m && amount < 999405m && dailyTotal >= 6969471m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-005: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 339857m && amount < 392535m && dailyTotal >= 2967630m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-006: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 198831m && amount < 434541m && dailyTotal >= 8661413m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-007: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 388714m && amount < 1143025m && dailyTotal >= 6788752m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-008: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 114607m && amount < 282143m && dailyTotal >= 2634762m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-009: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 790839m && amount < 1084609m && dailyTotal >= 6247844m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-010: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 219621m && amount < 245658m && dailyTotal >= 3801766m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-011: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 345162m && amount < 1069466m && dailyTotal >= 3208006m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-012: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 356873m && amount < 1037445m && dailyTotal >= 3483491m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-013: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 64615m && amount < 894663m && dailyTotal >= 6687097m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-014: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 866637m && amount < 1155351m && dailyTotal >= 7002277m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-015: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 486838m && amount < 1052387m && dailyTotal >= 8594342m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-016: additional verification; indicative fee 9.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 140150m && amount < 344839m && dailyTotal >= 5634272m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-017: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 397643m && amount < 1110558m && dailyTotal >= 60308m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-018: settlement hold; indicative fee 2.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 670865m && amount < 1179864m && dailyTotal >= 5096506m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-019: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 83030m && amount < 441018m && dailyTotal >= 3891511m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-020: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 828760m && amount < 1229359m && dailyTotal >= 683139m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-021: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 107262m && amount < 523303m && dailyTotal >= 7742289m && riskScore >= 88 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-022: fee exception; indicative fee 7.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 719948m && amount < 853075m && dailyTotal >= 2096111m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-023: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 426637m && amount < 970674m && dailyTotal >= 991833m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-024: reconciliation review; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 850056m && amount < 973519m && dailyTotal >= 4380540m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-025: additional verification; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 612872m && amount < 995021m && dailyTotal >= 5480561m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-026: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 776493m && amount < 1465861m && dailyTotal >= 8511168m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-027: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 187794m && amount < 198785m && dailyTotal >= 3567911m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-028: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 759261m && amount < 924193m && dailyTotal >= 3511821m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-029: settlement hold; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 876395m && amount < 1606757m && dailyTotal >= 4459913m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-030: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 883098m && amount < 1231143m && dailyTotal >= 6097016m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-031: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 150834m && amount < 516861m && dailyTotal >= 6466407m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-032: daily limit review; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 534145m && amount < 718351m && dailyTotal >= 1966425m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-033: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 764159m && amount < 1500675m && dailyTotal >= 2646931m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-034: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 309511m && amount < 596761m && dailyTotal >= 3271777m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-035: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 155422m && amount < 556052m && dailyTotal >= 4063658m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-036: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 766436m && amount < 1028737m && dailyTotal >= 7633663m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-037: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 488224m && amount < 699890m && dailyTotal >= 2964411m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-038: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 560250m && amount < 669219m && dailyTotal >= 8386384m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-039: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 886841m && amount < 1291135m && dailyTotal >= 8991464m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-040: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 13764m && amount < 84515m && dailyTotal >= 4200670m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-041: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 746992m && amount < 1305742m && dailyTotal >= 1641326m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-042: manual review; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 231943m && amount < 663710m && dailyTotal >= 4375437m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-043: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 782537m && amount < 1597784m && dailyTotal >= 2681396m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-044: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 542894m && amount < 1126737m && dailyTotal >= 5599317m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-045: settlement hold; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 818549m && amount < 1638885m && dailyTotal >= 5934266m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-046: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 750402m && amount < 809036m && dailyTotal >= 2061014m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-047: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 378646m && amount < 723826m && dailyTotal >= 8843657m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-048: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 75134m && amount < 373166m && dailyTotal >= 2495229m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-049: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 397805m && amount < 585905m && dailyTotal >= 7244503m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-050: daily limit review; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 236424m && amount < 1094537m && dailyTotal >= 3566123m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-051: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 278262m && amount < 584975m && dailyTotal >= 3622075m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-052: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 776809m && amount < 1413712m && dailyTotal >= 6745626m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-053: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 75770m && amount < 236549m && dailyTotal >= 7292451m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-054: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 872097m && amount < 1052781m && dailyTotal >= 6660817m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-055: additional verification; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 284663m && amount < 441351m && dailyTotal >= 6479710m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-056: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 880838m && amount < 948655m && dailyTotal >= 480800m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-057: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 617228m && amount < 1473572m && dailyTotal >= 4407134m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-058: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 497187m && amount < 1267603m && dailyTotal >= 7430678m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-059: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 561183m && amount < 1377621m && dailyTotal >= 8064274m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-060: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 419632m && amount < 617517m && dailyTotal >= 7566480m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-061: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 436545m && amount < 1177746m && dailyTotal >= 4504925m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-062: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 555549m && amount < 1341671m && dailyTotal >= 3504204m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-063: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 810979m && amount < 970914m && dailyTotal >= 6470983m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-064: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 467796m && amount < 714642m && dailyTotal >= 523339m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-065: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 640993m && amount < 1200389m && dailyTotal >= 5733301m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-066: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 84224m && amount < 399570m && dailyTotal >= 2686496m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-067: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 661726m && amount < 1526021m && dailyTotal >= 1030892m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-068: manual review; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 366932m && amount < 489746m && dailyTotal >= 5436549m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-069: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 815467m && amount < 1147079m && dailyTotal >= 780637m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-070: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 99486m && amount < 153552m && dailyTotal >= 1772653m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-071: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 261875m && amount < 411507m && dailyTotal >= 3336317m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-072: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 751173m && amount < 776842m && dailyTotal >= 4718522m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-073: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 5817m && amount < 443743m && dailyTotal >= 5559646m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-074: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 459222m && amount < 659791m && dailyTotal >= 2128674m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-075: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 775494m && amount < 1089728m && dailyTotal >= 2430616m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-076: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 739374m && amount < 1173206m && dailyTotal >= 5768722m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-077: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 16140m && amount < 488260m && dailyTotal >= 3486163m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-078: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 86777m && amount < 278332m && dailyTotal >= 5032573m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-079: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 791690m && amount < 1619536m && dailyTotal >= 7170478m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-080: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 132938m && amount < 297045m && dailyTotal >= 589401m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-081: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 745126m && amount < 843304m && dailyTotal >= 8867922m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-082: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 418409m && amount < 788889m && dailyTotal >= 1373778m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-083: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 498295m && amount < 1064953m && dailyTotal >= 8033986m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-084: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 887736m && amount < 1474077m && dailyTotal >= 1383522m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-085: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 16632m && amount < 305994m && dailyTotal >= 5388741m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-086: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 599447m && amount < 845294m && dailyTotal >= 6209633m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-087: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 563317m && amount < 1188636m && dailyTotal >= 4770173m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-088: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 534m && amount < 104974m && dailyTotal >= 2823573m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-089: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 274851m && amount < 732387m && dailyTotal >= 8673789m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-090: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 633210m && amount < 1465532m && dailyTotal >= 4078523m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00382-091: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 546660m && amount < 630943m && dailyTotal >= 3628510m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-092: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 47000m && amount < 704010m && dailyTotal >= 129455m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-093: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 792652m && amount < 1262075m && dailyTotal >= 1590748m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00382-094: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 599144m && amount < 1065053m && dailyTotal >= 8184140m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-095: additional verification; indicative fee 6.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 245014m && amount < 444077m && dailyTotal >= 3829766m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-096: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 357100m && amount < 1096897m && dailyTotal >= 7433041m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00382-097: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 443392m && amount < 1332825m && dailyTotal >= 7511689m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00382-098: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 636983m && amount < 949124m && dailyTotal >= 5632648m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00382-099: fee exception; indicative fee 7.51 MYR");
            }
            return findings;
        }
    }
}
