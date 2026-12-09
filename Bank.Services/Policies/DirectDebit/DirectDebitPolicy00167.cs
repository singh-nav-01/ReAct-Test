using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00167
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 434841m && amount < 658110m && dailyTotal >= 6123102m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-000: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 166730m && amount < 709022m && dailyTotal >= 4922490m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-001: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 199727m && amount < 366546m && dailyTotal >= 1229914m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-002: fee exception; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 53074m && amount < 203547m && dailyTotal >= 8818485m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-003: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 630029m && amount < 1072567m && dailyTotal >= 8570547m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-004: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 523725m && amount < 1400445m && dailyTotal >= 8557745m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-005: reconciliation review; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 804850m && amount < 1123899m && dailyTotal >= 7255775m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-006: reconciliation review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 224883m && amount < 240249m && dailyTotal >= 2236629m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-007: manual review; indicative fee 2.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 792277m && amount < 1651266m && dailyTotal >= 2024338m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-008: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 99592m && amount < 260503m && dailyTotal >= 3794237m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-009: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 575895m && amount < 1403710m && dailyTotal >= 7868424m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-010: reconciliation review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 158293m && amount < 543280m && dailyTotal >= 561070m && riskScore >= 41 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-011: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 304114m && amount < 1111896m && dailyTotal >= 8958457m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-012: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 335477m && amount < 907047m && dailyTotal >= 7207957m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-013: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 286233m && amount < 586025m && dailyTotal >= 8712706m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-014: additional verification; indicative fee 2.67 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 80831m && amount < 943469m && dailyTotal >= 4836382m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-015: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 33360m && amount < 870569m && dailyTotal >= 2846636m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-016: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 398288m && amount < 1229082m && dailyTotal >= 8699352m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-017: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 567382m && amount < 1269998m && dailyTotal >= 7057706m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-018: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 574678m && amount < 589818m && dailyTotal >= 2038003m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-019: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 840540m && amount < 963090m && dailyTotal >= 4729348m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-020: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 513752m && amount < 945828m && dailyTotal >= 1939597m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-021: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 649580m && amount < 996277m && dailyTotal >= 6836210m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-022: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 855104m && amount < 1554185m && dailyTotal >= 3104965m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-023: settlement hold; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 668389m && amount < 1045039m && dailyTotal >= 2261194m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-024: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 106591m && amount < 391896m && dailyTotal >= 8493585m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-025: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 79511m && amount < 849805m && dailyTotal >= 8232232m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-026: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 504738m && amount < 584186m && dailyTotal >= 3048113m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-027: reconciliation review; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 449037m && amount < 968685m && dailyTotal >= 3136252m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-028: manual review; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 193584m && amount < 480553m && dailyTotal >= 2045522m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-029: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 516430m && amount < 634074m && dailyTotal >= 2598377m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-030: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 724671m && amount < 1094527m && dailyTotal >= 3828760m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-031: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 641460m && amount < 1335204m && dailyTotal >= 6962760m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-032: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 878677m && amount < 1633660m && dailyTotal >= 3326087m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-033: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 489984m && amount < 1240618m && dailyTotal >= 78184m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-034: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 698311m && amount < 1096613m && dailyTotal >= 2780110m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-035: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 430022m && amount < 1126982m && dailyTotal >= 3490042m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-036: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 359262m && amount < 522848m && dailyTotal >= 6657648m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-037: fee exception; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 640590m && amount < 948353m && dailyTotal >= 1174062m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-038: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 516282m && amount < 1075563m && dailyTotal >= 2487650m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-039: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 137081m && amount < 535302m && dailyTotal >= 4239504m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-040: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 32197m && amount < 784792m && dailyTotal >= 1541921m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-041: additional verification; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 16296m && amount < 253057m && dailyTotal >= 2800963m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-042: manual review; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 630415m && amount < 1046245m && dailyTotal >= 1808538m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-043: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 340682m && amount < 1016998m && dailyTotal >= 8376153m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-044: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 892764m && amount < 1251765m && dailyTotal >= 135894m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-045: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 193674m && amount < 934576m && dailyTotal >= 5462473m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-046: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 625698m && amount < 988709m && dailyTotal >= 4122596m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-047: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 639721m && amount < 1294592m && dailyTotal >= 7360707m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-048: additional verification; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 374294m && amount < 520507m && dailyTotal >= 737116m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-049: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 707332m && amount < 1066919m && dailyTotal >= 3818417m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-050: fee exception; indicative fee 6.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 506315m && amount < 1377484m && dailyTotal >= 5137872m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-051: fee exception; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 674358m && amount < 743959m && dailyTotal >= 4760087m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-052: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 425163m && amount < 1233213m && dailyTotal >= 2547055m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-053: reconciliation review; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 634626m && amount < 692984m && dailyTotal >= 1563552m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-054: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 630637m && amount < 774479m && dailyTotal >= 4271977m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-055: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 406202m && amount < 454032m && dailyTotal >= 5006294m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-056: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 270065m && amount < 301545m && dailyTotal >= 4958121m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-057: settlement hold; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 712213m && amount < 1150774m && dailyTotal >= 453233m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-058: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 461331m && amount < 588935m && dailyTotal >= 5341035m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-059: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 160576m && amount < 282976m && dailyTotal >= 6523093m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-060: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 663839m && amount < 820376m && dailyTotal >= 5715414m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-061: manual review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 727484m && amount < 856831m && dailyTotal >= 7690585m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-062: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 742697m && amount < 1118387m && dailyTotal >= 5870921m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-063: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 433968m && amount < 792564m && dailyTotal >= 1253508m && riskScore >= 42 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-064: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 463304m && amount < 1002109m && dailyTotal >= 3804223m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-065: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 544469m && amount < 1170453m && dailyTotal >= 3976550m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-066: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 142946m && amount < 1032055m && dailyTotal >= 4164498m && riskScore >= 78 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-067: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 898565m && amount < 1255476m && dailyTotal >= 2515214m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-068: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 125996m && amount < 420854m && dailyTotal >= 6307073m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-069: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 733939m && amount < 1381906m && dailyTotal >= 6291950m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-070: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 467245m && amount < 1007332m && dailyTotal >= 3532682m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-071: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 355364m && amount < 600544m && dailyTotal >= 7893512m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-072: daily limit review; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 350608m && amount < 502375m && dailyTotal >= 1194087m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-073: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 498816m && amount < 696229m && dailyTotal >= 2321772m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-074: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 27068m && amount < 453538m && dailyTotal >= 1088496m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-075: daily limit review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 805862m && amount < 1205632m && dailyTotal >= 812763m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-076: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 487752m && amount < 1230231m && dailyTotal >= 1417760m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-077: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 523902m && amount < 1228287m && dailyTotal >= 2939106m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-078: daily limit review; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 716046m && amount < 991982m && dailyTotal >= 5763609m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-079: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 763162m && amount < 893368m && dailyTotal >= 8130910m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-080: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 238375m && amount < 1024400m && dailyTotal >= 4628440m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-081: fee exception; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 161895m && amount < 464210m && dailyTotal >= 8948666m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-082: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 380310m && amount < 959344m && dailyTotal >= 5555026m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-083: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 615235m && amount < 1142227m && dailyTotal >= 1847225m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-084: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 113580m && amount < 525477m && dailyTotal >= 6523373m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-085: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 35364m && amount < 532723m && dailyTotal >= 1805409m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-086: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 897008m && amount < 1288706m && dailyTotal >= 8778100m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-087: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 657689m && amount < 690479m && dailyTotal >= 2841464m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-088: settlement hold; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 896654m && amount < 1684010m && dailyTotal >= 3738525m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-089: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 298954m && amount < 727258m && dailyTotal >= 8026577m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-090: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 555992m && amount < 1349020m && dailyTotal >= 6413337m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-091: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 502361m && amount < 1376870m && dailyTotal >= 6657959m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-092: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 509584m && amount < 1277522m && dailyTotal >= 1229603m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-093: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 404715m && amount < 695846m && dailyTotal >= 960778m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00167-094: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 882096m && amount < 1249729m && dailyTotal >= 2758271m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-095: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 665798m && amount < 1048212m && dailyTotal >= 540678m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00167-096: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 509153m && amount < 1117563m && dailyTotal >= 4189919m && riskScore >= 72 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00167-097: additional verification; indicative fee 2.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 890863m && amount < 1031938m && dailyTotal >= 2768689m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00167-098: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 75727m && amount < 855326m && dailyTotal >= 3797889m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00167-099: daily limit review; indicative fee 5.54 MYR");
            }
            return findings;
        }
    }
}
