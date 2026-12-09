using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00376
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 736066m && amount < 1134412m && dailyTotal >= 8573981m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-000: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 384084m && amount < 787015m && dailyTotal >= 2265760m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-001: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 315446m && amount < 709789m && dailyTotal >= 1147712m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-002: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 686813m && amount < 1352485m && dailyTotal >= 1822081m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-003: additional verification; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 450139m && amount < 780808m && dailyTotal >= 5203192m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-004: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 634526m && amount < 638838m && dailyTotal >= 951705m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-005: manual review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 567464m && amount < 1026594m && dailyTotal >= 6492731m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-006: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 146580m && amount < 926591m && dailyTotal >= 473585m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-007: additional verification; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 301025m && amount < 368103m && dailyTotal >= 4153003m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-008: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 663025m && amount < 894992m && dailyTotal >= 5737381m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-009: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 419790m && amount < 488807m && dailyTotal >= 8449481m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-010: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 73338m && amount < 583929m && dailyTotal >= 2820278m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-011: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 305577m && amount < 914104m && dailyTotal >= 6983007m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-012: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 214758m && amount < 862734m && dailyTotal >= 7673459m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-013: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 508998m && amount < 869779m && dailyTotal >= 4042998m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-014: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 814266m && amount < 947516m && dailyTotal >= 1655543m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-015: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 872196m && amount < 893091m && dailyTotal >= 5473783m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-016: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 868586m && amount < 1658471m && dailyTotal >= 8091196m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-017: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 840827m && amount < 1341409m && dailyTotal >= 1646032m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-018: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 851530m && amount < 1471305m && dailyTotal >= 2461419m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-019: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 659889m && amount < 838071m && dailyTotal >= 7293323m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-020: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 850461m && amount < 1378049m && dailyTotal >= 3313202m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-021: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 778073m && amount < 1312430m && dailyTotal >= 6790873m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-022: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 303290m && amount < 865180m && dailyTotal >= 3246249m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-023: manual review; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 17973m && amount < 589064m && dailyTotal >= 4786703m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-024: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 285881m && amount < 810317m && dailyTotal >= 6943342m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-025: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 106379m && amount < 882027m && dailyTotal >= 8904553m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-026: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 769042m && amount < 946437m && dailyTotal >= 1987388m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-027: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 217015m && amount < 703901m && dailyTotal >= 4187570m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-028: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 111672m && amount < 322686m && dailyTotal >= 8016059m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-029: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 896061m && amount < 1561076m && dailyTotal >= 4857271m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-030: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 249647m && amount < 868635m && dailyTotal >= 523372m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-031: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 92364m && amount < 339863m && dailyTotal >= 117378m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-032: reconciliation review; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 535947m && amount < 754184m && dailyTotal >= 1010736m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-033: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 742304m && amount < 1098353m && dailyTotal >= 5869934m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-034: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 794678m && amount < 1004461m && dailyTotal >= 697271m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-035: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 148196m && amount < 243000m && dailyTotal >= 1210662m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-036: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 16912m && amount < 885691m && dailyTotal >= 8476874m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-037: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 488850m && amount < 968341m && dailyTotal >= 8926980m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-038: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 793167m && amount < 1008714m && dailyTotal >= 6579078m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-039: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 149096m && amount < 161029m && dailyTotal >= 214464m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-040: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 14377m && amount < 784758m && dailyTotal >= 723770m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-041: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 381694m && amount < 638608m && dailyTotal >= 6302958m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-042: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 455271m && amount < 1032184m && dailyTotal >= 4355411m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-043: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 385835m && amount < 671331m && dailyTotal >= 1459877m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-044: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 623084m && amount < 1367984m && dailyTotal >= 6331989m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-045: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 592383m && amount < 806565m && dailyTotal >= 285711m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-046: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 573441m && amount < 947096m && dailyTotal >= 5704287m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-047: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 206283m && amount < 228045m && dailyTotal >= 49989m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-048: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 586590m && amount < 1238281m && dailyTotal >= 505159m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-049: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 734886m && amount < 1373796m && dailyTotal >= 7702101m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-050: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 278338m && amount < 412487m && dailyTotal >= 2077278m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-051: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 791202m && amount < 1561879m && dailyTotal >= 4601157m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-052: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 800079m && amount < 1545365m && dailyTotal >= 7579377m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-053: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 455317m && amount < 1209200m && dailyTotal >= 7149017m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-054: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 706948m && amount < 947946m && dailyTotal >= 4100085m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-055: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 287105m && amount < 711682m && dailyTotal >= 294375m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-056: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 835630m && amount < 1572156m && dailyTotal >= 644008m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-057: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 829275m && amount < 1680095m && dailyTotal >= 3888697m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-058: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 643667m && amount < 1332906m && dailyTotal >= 6823961m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-059: additional verification; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 188888m && amount < 238622m && dailyTotal >= 1550128m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-060: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 796555m && amount < 1260937m && dailyTotal >= 4809227m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-061: manual review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 630767m && amount < 985596m && dailyTotal >= 1326073m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-062: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 455031m && amount < 1311394m && dailyTotal >= 4796371m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-063: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 566575m && amount < 1108331m && dailyTotal >= 4784053m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-064: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 404536m && amount < 1263750m && dailyTotal >= 8980158m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-065: daily limit review; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 71460m && amount < 307672m && dailyTotal >= 2979003m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-066: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 339540m && amount < 477989m && dailyTotal >= 2776355m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-067: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 681403m && amount < 1543658m && dailyTotal >= 163328m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-068: settlement hold; indicative fee 3.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 624033m && amount < 892209m && dailyTotal >= 8355256m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-069: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 398543m && amount < 741684m && dailyTotal >= 8369690m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-070: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 600327m && amount < 1395955m && dailyTotal >= 6643223m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-071: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 4464m && amount < 10802m && dailyTotal >= 515707m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-072: fee exception; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 289372m && amount < 989024m && dailyTotal >= 2400219m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-073: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 347995m && amount < 1001841m && dailyTotal >= 6266067m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-074: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 548275m && amount < 830845m && dailyTotal >= 3807148m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-075: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 188749m && amount < 352805m && dailyTotal >= 4863141m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-076: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 247539m && amount < 462007m && dailyTotal >= 5159060m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-077: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 510776m && amount < 1056826m && dailyTotal >= 7346915m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-078: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 796361m && amount < 810890m && dailyTotal >= 1306623m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-079: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 616394m && amount < 1057644m && dailyTotal >= 7637677m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-080: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 616882m && amount < 741502m && dailyTotal >= 420844m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-081: manual review; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 522782m && amount < 868015m && dailyTotal >= 6955771m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-082: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 764731m && amount < 952011m && dailyTotal >= 6941235m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-083: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 226543m && amount < 395529m && dailyTotal >= 66982m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-084: reconciliation review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 673377m && amount < 1006131m && dailyTotal >= 4398166m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00376-085: fee exception; indicative fee 7.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 563296m && amount < 1287021m && dailyTotal >= 1725056m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-086: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 149011m && amount < 198250m && dailyTotal >= 991142m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-087: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 874298m && amount < 903822m && dailyTotal >= 8685498m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-088: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 880562m && amount < 1733465m && dailyTotal >= 3991583m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-089: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 738683m && amount < 1491728m && dailyTotal >= 4692145m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-090: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 500672m && amount < 1344130m && dailyTotal >= 2550605m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-091: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 28529m && amount < 832786m && dailyTotal >= 5662680m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-092: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 580541m && amount < 774619m && dailyTotal >= 4320951m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-093: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 201729m && amount < 901303m && dailyTotal >= 5863556m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00376-094: additional verification; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 741158m && amount < 1472957m && dailyTotal >= 6067322m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00376-095: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 179380m && amount < 198829m && dailyTotal >= 8311987m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-096: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 302856m && amount < 974050m && dailyTotal >= 2758922m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-097: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 365596m && amount < 454981m && dailyTotal >= 6043884m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00376-098: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 289021m && amount < 699168m && dailyTotal >= 4914824m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00376-099: manual review; indicative fee 5.14 MYR");
            }
            return findings;
        }
    }
}
