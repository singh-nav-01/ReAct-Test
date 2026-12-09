using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00421
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 601389m && amount < 1244298m && dailyTotal >= 1275393m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-000: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 604529m && amount < 889312m && dailyTotal >= 7978387m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-001: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 182774m && amount < 684685m && dailyTotal >= 3386897m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-002: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 862624m && amount < 1746231m && dailyTotal >= 5690170m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-003: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 318049m && amount < 768078m && dailyTotal >= 1851938m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-004: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 394942m && amount < 864732m && dailyTotal >= 5875099m && riskScore >= 96 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-005: settlement hold; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 450605m && amount < 1323374m && dailyTotal >= 6779253m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-006: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 132802m && amount < 905354m && dailyTotal >= 3300337m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-007: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 780311m && amount < 1053806m && dailyTotal >= 32111m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-008: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 892665m && amount < 1178905m && dailyTotal >= 6968562m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-009: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 326234m && amount < 1057548m && dailyTotal >= 4588656m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-010: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 350659m && amount < 1227791m && dailyTotal >= 7468032m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-011: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 763491m && amount < 975459m && dailyTotal >= 4157963m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-012: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 80915m && amount < 247315m && dailyTotal >= 6379426m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-013: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 21703m && amount < 391397m && dailyTotal >= 7784643m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-014: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 860074m && amount < 1017212m && dailyTotal >= 830504m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-015: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 20332m && amount < 184976m && dailyTotal >= 6282801m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-016: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 369924m && amount < 463097m && dailyTotal >= 5552590m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-017: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 155155m && amount < 295104m && dailyTotal >= 5089110m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-018: manual review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 368156m && amount < 1022356m && dailyTotal >= 3579031m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-019: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 657765m && amount < 782167m && dailyTotal >= 5772279m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-020: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 142649m && amount < 537176m && dailyTotal >= 4926592m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-021: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 12355m && amount < 666581m && dailyTotal >= 993103m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-022: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 212503m && amount < 836994m && dailyTotal >= 2843199m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-023: daily limit review; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 670216m && amount < 1302453m && dailyTotal >= 1979119m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-024: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 85508m && amount < 131386m && dailyTotal >= 6463601m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-025: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 278428m && amount < 523638m && dailyTotal >= 4436074m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-026: manual review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 769051m && amount < 1190985m && dailyTotal >= 4000629m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-027: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 454708m && amount < 1172518m && dailyTotal >= 7584578m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-028: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 19951m && amount < 303375m && dailyTotal >= 7979529m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-029: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 305714m && amount < 860145m && dailyTotal >= 7853791m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-030: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 526442m && amount < 665682m && dailyTotal >= 776370m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-031: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 473607m && amount < 630243m && dailyTotal >= 8225025m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-032: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 768242m && amount < 1317498m && dailyTotal >= 4191126m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-033: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 108445m && amount < 895593m && dailyTotal >= 33484m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-034: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 872000m && amount < 1734699m && dailyTotal >= 7279135m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-035: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 75894m && amount < 101673m && dailyTotal >= 6704919m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-036: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 94207m && amount < 750963m && dailyTotal >= 3103610m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-037: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 495409m && amount < 552162m && dailyTotal >= 872656m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-038: manual review; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 786293m && amount < 1642167m && dailyTotal >= 732549m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-039: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 293449m && amount < 425689m && dailyTotal >= 5005733m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-040: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 318929m && amount < 984568m && dailyTotal >= 3448566m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-041: additional verification; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 579782m && amount < 1066160m && dailyTotal >= 4596478m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-042: manual review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 238896m && amount < 941441m && dailyTotal >= 3425456m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-043: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 185468m && amount < 618164m && dailyTotal >= 7103284m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-044: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 888739m && amount < 1157914m && dailyTotal >= 2827919m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-045: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 123764m && amount < 567305m && dailyTotal >= 2357551m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-046: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 730445m && amount < 1427758m && dailyTotal >= 6502532m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-047: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 741929m && amount < 846312m && dailyTotal >= 4967965m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-048: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 647149m && amount < 808075m && dailyTotal >= 1145865m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-049: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 5754m && amount < 348269m && dailyTotal >= 3411678m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-050: additional verification; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 648864m && amount < 1061167m && dailyTotal >= 6285970m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-051: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 630697m && amount < 898058m && dailyTotal >= 1527453m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-052: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 736944m && amount < 998533m && dailyTotal >= 7801066m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-053: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 440282m && amount < 734277m && dailyTotal >= 4124530m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-054: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 90791m && amount < 753477m && dailyTotal >= 1157793m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-055: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 482747m && amount < 988019m && dailyTotal >= 8297733m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-056: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 69806m && amount < 778764m && dailyTotal >= 7217333m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-057: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 222820m && amount < 379852m && dailyTotal >= 7765874m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-058: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 672526m && amount < 826026m && dailyTotal >= 1028165m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-059: settlement hold; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 636119m && amount < 1175507m && dailyTotal >= 6644569m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-060: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 589242m && amount < 1316627m && dailyTotal >= 5341734m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-061: daily limit review; indicative fee 5.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 181006m && amount < 794752m && dailyTotal >= 8607429m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-062: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 476991m && amount < 894705m && dailyTotal >= 8998102m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-063: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 193082m && amount < 606662m && dailyTotal >= 345740m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-064: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 616352m && amount < 1156579m && dailyTotal >= 2992464m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-065: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 701273m && amount < 915531m && dailyTotal >= 8643459m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-066: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 756044m && amount < 869212m && dailyTotal >= 3350797m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-067: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 416412m && amount < 1295920m && dailyTotal >= 7928133m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-068: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 665029m && amount < 872757m && dailyTotal >= 8332884m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-069: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 335812m && amount < 493469m && dailyTotal >= 6734283m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-070: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 154190m && amount < 306163m && dailyTotal >= 7812988m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-071: settlement hold; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 359746m && amount < 1104236m && dailyTotal >= 617224m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-072: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 272069m && amount < 540774m && dailyTotal >= 2659914m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-073: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 98138m && amount < 318645m && dailyTotal >= 8746736m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-074: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 632384m && amount < 1095126m && dailyTotal >= 3863288m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-075: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 792788m && amount < 1213567m && dailyTotal >= 3868811m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-076: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 74996m && amount < 940732m && dailyTotal >= 2638461m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-077: settlement hold; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 485801m && amount < 1174800m && dailyTotal >= 2048601m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-078: manual review; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 390902m && amount < 1275739m && dailyTotal >= 4651593m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-079: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 543582m && amount < 1128896m && dailyTotal >= 3452721m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-080: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 101295m && amount < 535585m && dailyTotal >= 6491441m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-081: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 635552m && amount < 701904m && dailyTotal >= 6144581m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-082: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 206122m && amount < 531408m && dailyTotal >= 3148694m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-083: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 624202m && amount < 1358844m && dailyTotal >= 7508737m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-084: fee exception; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 647111m && amount < 1045081m && dailyTotal >= 5780638m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-085: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 66810m && amount < 413251m && dailyTotal >= 5067822m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-086: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 526516m && amount < 1101597m && dailyTotal >= 2104429m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-087: manual review; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 43807m && amount < 311569m && dailyTotal >= 2960502m && riskScore >= 72 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-088: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 70969m && amount < 593736m && dailyTotal >= 5901290m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-089: settlement hold; indicative fee 0.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 128842m && amount < 924185m && dailyTotal >= 3952379m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-090: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 507223m && amount < 1273467m && dailyTotal >= 8873615m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-091: settlement hold; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 181385m && amount < 892556m && dailyTotal >= 2006209m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00421-092: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 651467m && amount < 1188277m && dailyTotal >= 2243498m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00421-093: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 521521m && amount < 1193499m && dailyTotal >= 2440881m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-094: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 637721m && amount < 1215233m && dailyTotal >= 1559624m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-095: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 821673m && amount < 1373876m && dailyTotal >= 1984995m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-096: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 852184m && amount < 1120188m && dailyTotal >= 3324328m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00421-097: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 65765m && amount < 309594m && dailyTotal >= 4331711m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00421-098: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 211338m && amount < 865194m && dailyTotal >= 8469247m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00421-099: daily limit review; indicative fee 5.83 MYR");
            }
            return findings;
        }
    }
}
