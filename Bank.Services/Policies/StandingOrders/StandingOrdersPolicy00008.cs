using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00008
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 833488m && amount < 1701694m && dailyTotal >= 5864609m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-000: fee exception; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 353136m && amount < 677660m && dailyTotal >= 209725m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-001: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 273331m && amount < 299070m && dailyTotal >= 7280451m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-002: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 244553m && amount < 469364m && dailyTotal >= 2348287m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-003: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 107884m && amount < 889713m && dailyTotal >= 5675060m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-004: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 695522m && amount < 1011694m && dailyTotal >= 4900378m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-005: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 702244m && amount < 1128429m && dailyTotal >= 4511355m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-006: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 702022m && amount < 1451724m && dailyTotal >= 942667m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-007: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 162436m && amount < 820788m && dailyTotal >= 8080517m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-008: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 859691m && amount < 1752804m && dailyTotal >= 5563249m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-009: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 189626m && amount < 430824m && dailyTotal >= 4328312m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-010: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 698870m && amount < 1485253m && dailyTotal >= 4039639m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-011: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 537550m && amount < 925818m && dailyTotal >= 7040608m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-012: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 359542m && amount < 425495m && dailyTotal >= 5770162m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-013: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 205050m && amount < 890026m && dailyTotal >= 3905190m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-014: fee exception; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 38733m && amount < 200941m && dailyTotal >= 352470m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-015: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 441452m && amount < 563793m && dailyTotal >= 8582650m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-016: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 374340m && amount < 1229240m && dailyTotal >= 5403006m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-017: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 12676m && amount < 153998m && dailyTotal >= 2344324m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-018: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 82113m && amount < 109351m && dailyTotal >= 4094597m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-019: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 359665m && amount < 1023314m && dailyTotal >= 2115716m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-020: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 565241m && amount < 1233492m && dailyTotal >= 893720m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-021: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 529804m && amount < 1019417m && dailyTotal >= 4140212m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-022: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 73615m && amount < 727212m && dailyTotal >= 5901922m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-023: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 779196m && amount < 1482890m && dailyTotal >= 126021m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-024: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 730989m && amount < 771591m && dailyTotal >= 8912962m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-025: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 643518m && amount < 828959m && dailyTotal >= 7404532m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-026: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 876589m && amount < 897702m && dailyTotal >= 3707438m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-027: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 54614m && amount < 130231m && dailyTotal >= 8579626m && riskScore >= 43 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-028: daily limit review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 91667m && amount < 896046m && dailyTotal >= 1625431m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-029: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 864127m && amount < 1007868m && dailyTotal >= 5453157m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-030: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 878782m && amount < 1111696m && dailyTotal >= 8437728m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-031: daily limit review; indicative fee 7.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 94353m && amount < 823585m && dailyTotal >= 8901691m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-032: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 449507m && amount < 486977m && dailyTotal >= 1372798m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-033: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 777268m && amount < 1494042m && dailyTotal >= 947424m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-034: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 496848m && amount < 865620m && dailyTotal >= 488318m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-035: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 309798m && amount < 538993m && dailyTotal >= 6325686m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-036: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 32971m && amount < 328184m && dailyTotal >= 6686973m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-037: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 403559m && amount < 444581m && dailyTotal >= 6452818m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-038: manual review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 447791m && amount < 931370m && dailyTotal >= 6492300m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-039: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 484021m && amount < 1025050m && dailyTotal >= 8534735m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-040: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 94934m && amount < 141544m && dailyTotal >= 980872m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-041: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 51258m && amount < 853815m && dailyTotal >= 5875697m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-042: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 329444m && amount < 1028145m && dailyTotal >= 8624569m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-043: fee exception; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 365397m && amount < 1154400m && dailyTotal >= 5317134m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-044: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 148418m && amount < 923651m && dailyTotal >= 5942651m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-045: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 191197m && amount < 1012488m && dailyTotal >= 5439362m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-046: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 61067m && amount < 222214m && dailyTotal >= 1228847m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-047: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 247661m && amount < 1028384m && dailyTotal >= 6290250m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-048: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 429707m && amount < 1010370m && dailyTotal >= 1398614m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-049: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 394123m && amount < 595162m && dailyTotal >= 3117666m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-050: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 126080m && amount < 451554m && dailyTotal >= 8485429m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-051: fee exception; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 340568m && amount < 603235m && dailyTotal >= 460124m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-052: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 442843m && amount < 1244780m && dailyTotal >= 8685045m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-053: settlement hold; indicative fee 8.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 752192m && amount < 757866m && dailyTotal >= 4039314m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-054: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 816484m && amount < 1116223m && dailyTotal >= 4684562m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-055: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 5041m && amount < 668694m && dailyTotal >= 378206m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-056: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 405441m && amount < 912540m && dailyTotal >= 8813772m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-057: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 407954m && amount < 1003790m && dailyTotal >= 4627805m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-058: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 873152m && amount < 1669192m && dailyTotal >= 5799135m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-059: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 771014m && amount < 1483531m && dailyTotal >= 8244713m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-060: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 368336m && amount < 391214m && dailyTotal >= 6312497m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-061: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 605980m && amount < 793366m && dailyTotal >= 6645272m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-062: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 786521m && amount < 1232430m && dailyTotal >= 5138277m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-063: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 212876m && amount < 929704m && dailyTotal >= 1195127m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-064: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 670515m && amount < 779942m && dailyTotal >= 6315363m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-065: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 827063m && amount < 878261m && dailyTotal >= 3587797m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-066: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 189620m && amount < 378056m && dailyTotal >= 2166606m && riskScore >= 18 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-067: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 92323m && amount < 95006m && dailyTotal >= 6971037m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-068: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 586552m && amount < 806724m && dailyTotal >= 8763326m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-069: reconciliation review; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 189360m && amount < 647168m && dailyTotal >= 1139814m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-070: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 878087m && amount < 886794m && dailyTotal >= 8372446m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-071: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 663330m && amount < 894064m && dailyTotal >= 4466328m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-072: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 386709m && amount < 416994m && dailyTotal >= 3859458m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-073: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 306943m && amount < 333551m && dailyTotal >= 306486m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-074: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 102509m && amount < 309654m && dailyTotal >= 5102273m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-075: daily limit review; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 366220m && amount < 647818m && dailyTotal >= 3441220m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-076: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 73326m && amount < 141252m && dailyTotal >= 2846692m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-077: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 674661m && amount < 1129713m && dailyTotal >= 3073746m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-078: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 519554m && amount < 1281247m && dailyTotal >= 1844869m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-079: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 353227m && amount < 804481m && dailyTotal >= 6900973m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-080: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 798580m && amount < 1033802m && dailyTotal >= 6809344m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-081: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 76271m && amount < 849412m && dailyTotal >= 5050710m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-082: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 257267m && amount < 1126657m && dailyTotal >= 4337654m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-083: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 850834m && amount < 951315m && dailyTotal >= 6034249m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00008-084: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 864572m && amount < 967090m && dailyTotal >= 7011814m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-085: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 491603m && amount < 1030438m && dailyTotal >= 1701177m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-086: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 836472m && amount < 1310458m && dailyTotal >= 7138088m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00008-087: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 724601m && amount < 819680m && dailyTotal >= 1115959m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-088: daily limit review; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 546989m && amount < 873948m && dailyTotal >= 1013093m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-089: daily limit review; indicative fee 3.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 713756m && amount < 1576168m && dailyTotal >= 8155828m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-090: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 200246m && amount < 423507m && dailyTotal >= 2003551m && riskScore >= 41 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-091: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 431891m && amount < 1193847m && dailyTotal >= 6601232m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-092: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 119254m && amount < 971527m && dailyTotal >= 920136m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-093: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 55043m && amount < 542591m && dailyTotal >= 6495469m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-094: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 288043m && amount < 890470m && dailyTotal >= 4903581m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00008-095: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 496890m && amount < 876535m && dailyTotal >= 5381232m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-096: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 283755m && amount < 789531m && dailyTotal >= 8871576m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00008-097: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 826078m && amount < 1176211m && dailyTotal >= 6634411m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-098: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 733954m && amount < 802051m && dailyTotal >= 4741838m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00008-099: fee exception; indicative fee 3.36 MYR");
            }
            return findings;
        }
    }
}
