using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00328
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 458355m && amount < 1224318m && dailyTotal >= 8765845m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-000: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 847830m && amount < 1286309m && dailyTotal >= 7839555m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-001: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 381931m && amount < 585965m && dailyTotal >= 5936991m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-002: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 878239m && amount < 1438873m && dailyTotal >= 1630963m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-003: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 776482m && amount < 1080154m && dailyTotal >= 3041617m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-004: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 76308m && amount < 671140m && dailyTotal >= 2118200m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-005: settlement hold; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 418806m && amount < 1194394m && dailyTotal >= 8475492m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-006: daily limit review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 138374m && amount < 889677m && dailyTotal >= 968927m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-007: manual review; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 495317m && amount < 1338736m && dailyTotal >= 1734499m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-008: reconciliation review; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 229222m && amount < 743333m && dailyTotal >= 4059498m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-009: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 66848m && amount < 794166m && dailyTotal >= 5583935m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-010: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 514403m && amount < 670767m && dailyTotal >= 4994395m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-011: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 219482m && amount < 797573m && dailyTotal >= 4297071m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-012: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 373276m && amount < 544992m && dailyTotal >= 2850990m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-013: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 653932m && amount < 1053922m && dailyTotal >= 5452232m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-014: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 213953m && amount < 652733m && dailyTotal >= 4312080m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-015: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 92072m && amount < 610804m && dailyTotal >= 882713m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-016: reconciliation review; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 225936m && amount < 580229m && dailyTotal >= 5194221m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-017: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 718973m && amount < 725383m && dailyTotal >= 431378m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-018: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 813043m && amount < 1010720m && dailyTotal >= 8359228m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-019: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 739656m && amount < 1081858m && dailyTotal >= 311754m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-020: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 671530m && amount < 1351999m && dailyTotal >= 8383029m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-021: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 447278m && amount < 954457m && dailyTotal >= 7575010m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-022: reconciliation review; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 140540m && amount < 532165m && dailyTotal >= 6607920m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-023: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 238092m && amount < 581552m && dailyTotal >= 8219872m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-024: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 269722m && amount < 466037m && dailyTotal >= 2183308m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-025: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 774682m && amount < 807023m && dailyTotal >= 284540m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-026: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 349171m && amount < 926887m && dailyTotal >= 6483939m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-027: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 557481m && amount < 1261973m && dailyTotal >= 7376397m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-028: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 618212m && amount < 1214640m && dailyTotal >= 1869114m && riskScore >= 93 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-029: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 838457m && amount < 1032448m && dailyTotal >= 1158398m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-030: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 834638m && amount < 1411532m && dailyTotal >= 6557028m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-031: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 374010m && amount < 1189813m && dailyTotal >= 4256863m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-032: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 12963m && amount < 489914m && dailyTotal >= 7643729m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-033: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 438950m && amount < 813533m && dailyTotal >= 105609m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-034: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 387737m && amount < 1174321m && dailyTotal >= 4941598m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-035: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 134456m && amount < 746088m && dailyTotal >= 4091398m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-036: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 696813m && amount < 1166868m && dailyTotal >= 4583923m && riskScore >= 70 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-037: fee exception; indicative fee 3.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 874443m && amount < 1673810m && dailyTotal >= 7678170m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-038: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 810661m && amount < 1011136m && dailyTotal >= 1844663m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-039: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 586199m && amount < 784360m && dailyTotal >= 3145317m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-040: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 207985m && amount < 730973m && dailyTotal >= 1049218m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-041: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 766407m && amount < 1345995m && dailyTotal >= 7925093m && riskScore >= 46 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-042: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 214172m && amount < 261263m && dailyTotal >= 5244283m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-043: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 556998m && amount < 1425118m && dailyTotal >= 8819922m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-044: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 557705m && amount < 586472m && dailyTotal >= 4642540m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-045: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 174009m && amount < 270226m && dailyTotal >= 4424696m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-046: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 734341m && amount < 1287172m && dailyTotal >= 4001769m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-047: additional verification; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 782339m && amount < 1611033m && dailyTotal >= 862757m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-048: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 582248m && amount < 1020370m && dailyTotal >= 8249176m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-049: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 323066m && amount < 1165196m && dailyTotal >= 5382955m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-050: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 841043m && amount < 1020952m && dailyTotal >= 3441189m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-051: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 390255m && amount < 424553m && dailyTotal >= 2963255m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-052: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 120264m && amount < 813902m && dailyTotal >= 6795959m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-053: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 340971m && amount < 568298m && dailyTotal >= 4334408m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-054: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 75531m && amount < 147612m && dailyTotal >= 3819191m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-055: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 503977m && amount < 874214m && dailyTotal >= 3936021m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-056: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 353396m && amount < 642064m && dailyTotal >= 3821845m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-057: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 47935m && amount < 218989m && dailyTotal >= 2877352m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-058: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 687151m && amount < 1100604m && dailyTotal >= 117545m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-059: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 395184m && amount < 852508m && dailyTotal >= 5586279m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-060: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 581478m && amount < 1041000m && dailyTotal >= 6878114m && riskScore >= 96 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-061: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 590344m && amount < 924796m && dailyTotal >= 1671779m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-062: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 356236m && amount < 688391m && dailyTotal >= 8753650m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-063: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 494333m && amount < 1145021m && dailyTotal >= 5905000m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-064: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 825849m && amount < 1482442m && dailyTotal >= 7900069m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-065: fee exception; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 418620m && amount < 448582m && dailyTotal >= 8634262m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-066: fee exception; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 455299m && amount < 815844m && dailyTotal >= 6485477m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-067: manual review; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 49093m && amount < 162413m && dailyTotal >= 1725505m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-068: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 395635m && amount < 859865m && dailyTotal >= 6370941m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-069: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 484576m && amount < 596268m && dailyTotal >= 6240500m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-070: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 615682m && amount < 1418184m && dailyTotal >= 4688578m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-071: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 782375m && amount < 804789m && dailyTotal >= 6938176m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-072: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 295595m && amount < 1161613m && dailyTotal >= 7137622m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-073: additional verification; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 880426m && amount < 957571m && dailyTotal >= 7428746m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-074: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 64341m && amount < 765077m && dailyTotal >= 5717117m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-075: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 734061m && amount < 1210476m && dailyTotal >= 8637839m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-076: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 749537m && amount < 1197148m && dailyTotal >= 4697642m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-077: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 215646m && amount < 754355m && dailyTotal >= 5219287m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-078: reconciliation review; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 683450m && amount < 1308442m && dailyTotal >= 8841648m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-079: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 611659m && amount < 1226048m && dailyTotal >= 1261506m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-080: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 630004m && amount < 1007420m && dailyTotal >= 380857m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-081: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 67031m && amount < 732986m && dailyTotal >= 2176696m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-082: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 10824m && amount < 684576m && dailyTotal >= 3159326m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-083: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 479121m && amount < 790081m && dailyTotal >= 595509m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-084: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 417028m && amount < 488156m && dailyTotal >= 5210061m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-085: manual review; indicative fee 3.76 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 630294m && amount < 709658m && dailyTotal >= 6451557m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-086: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 769707m && amount < 1422098m && dailyTotal >= 2495185m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-087: daily limit review; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 182188m && amount < 995622m && dailyTotal >= 4907650m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-088: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 432523m && amount < 625571m && dailyTotal >= 7359642m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-089: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 899715m && amount < 1514144m && dailyTotal >= 8403823m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-090: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 869766m && amount < 1688137m && dailyTotal >= 7705968m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-091: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 89591m && amount < 813762m && dailyTotal >= 497825m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-092: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 183524m && amount < 1000104m && dailyTotal >= 4046386m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00328-093: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 473337m && amount < 562730m && dailyTotal >= 6800611m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-094: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 742931m && amount < 827141m && dailyTotal >= 5302281m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00328-095: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 52305m && amount < 892428m && dailyTotal >= 286374m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00328-096: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 771170m && amount < 911553m && dailyTotal >= 2148136m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-097: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 429216m && amount < 594715m && dailyTotal >= 1319736m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00328-098: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 827656m && amount < 880185m && dailyTotal >= 5186614m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00328-099: settlement hold; indicative fee 4.33 MYR");
            }
            return findings;
        }
    }
}
