using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00670
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 458378m && amount < 506222m && dailyTotal >= 6987132m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-000: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 130375m && amount < 342068m && dailyTotal >= 5155572m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-001: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 674692m && amount < 1099168m && dailyTotal >= 4391927m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-002: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 187224m && amount < 264610m && dailyTotal >= 2227956m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-003: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 868251m && amount < 1249400m && dailyTotal >= 8170816m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-004: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 77563m && amount < 634655m && dailyTotal >= 7861538m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-005: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 586859m && amount < 1438875m && dailyTotal >= 2472252m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-006: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 212511m && amount < 1089369m && dailyTotal >= 2564328m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-007: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 30661m && amount < 497482m && dailyTotal >= 2258090m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-008: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 493982m && amount < 957201m && dailyTotal >= 4432555m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-009: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 742720m && amount < 1062719m && dailyTotal >= 8876736m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-010: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 200343m && amount < 477311m && dailyTotal >= 8442030m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-011: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 635733m && amount < 889983m && dailyTotal >= 6435854m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-012: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 388392m && amount < 1173562m && dailyTotal >= 8367282m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-013: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 104541m && amount < 184598m && dailyTotal >= 8079593m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-014: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 125615m && amount < 772950m && dailyTotal >= 5738991m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-015: fee exception; indicative fee 2.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 739750m && amount < 1513243m && dailyTotal >= 5018137m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-016: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 864127m && amount < 1086688m && dailyTotal >= 434224m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-017: manual review; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 838241m && amount < 1327681m && dailyTotal >= 6780560m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-018: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 729158m && amount < 856649m && dailyTotal >= 1743865m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-019: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 36894m && amount < 207363m && dailyTotal >= 7661629m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-020: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 179736m && amount < 227842m && dailyTotal >= 2265277m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-021: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 283649m && amount < 975711m && dailyTotal >= 5392679m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-022: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 261589m && amount < 769381m && dailyTotal >= 2041221m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-023: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 818954m && amount < 1338144m && dailyTotal >= 8684135m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-024: fee exception; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 158348m && amount < 487874m && dailyTotal >= 7653684m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-025: daily limit review; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 729320m && amount < 1387225m && dailyTotal >= 1084499m && riskScore >= 50 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-026: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 563392m && amount < 743041m && dailyTotal >= 6979279m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-027: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 55748m && amount < 833772m && dailyTotal >= 2748098m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-028: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 283586m && amount < 912082m && dailyTotal >= 5776856m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-029: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 499669m && amount < 681537m && dailyTotal >= 5641282m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-030: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 227952m && amount < 327515m && dailyTotal >= 4616610m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-031: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 762555m && amount < 1227555m && dailyTotal >= 6636605m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-032: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 156583m && amount < 757643m && dailyTotal >= 573440m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-033: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 650903m && amount < 782239m && dailyTotal >= 3436518m && riskScore >= 89 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-034: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 432493m && amount < 1285149m && dailyTotal >= 6608869m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-035: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 800496m && amount < 1215267m && dailyTotal >= 3753573m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-036: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 127245m && amount < 616475m && dailyTotal >= 4205682m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-037: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 18123m && amount < 518762m && dailyTotal >= 5262766m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-038: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 75829m && amount < 686644m && dailyTotal >= 5514656m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-039: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 393452m && amount < 511750m && dailyTotal >= 3000236m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-040: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 408305m && amount < 1116657m && dailyTotal >= 438243m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-041: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 256197m && amount < 960800m && dailyTotal >= 6763987m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-042: manual review; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 748552m && amount < 1587414m && dailyTotal >= 8086150m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-043: reconciliation review; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 257230m && amount < 563730m && dailyTotal >= 4543570m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-044: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 35521m && amount < 884255m && dailyTotal >= 5824384m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-045: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 583988m && amount < 1344445m && dailyTotal >= 1992701m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-046: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 263612m && amount < 358307m && dailyTotal >= 4243281m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-047: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 170815m && amount < 590525m && dailyTotal >= 3660484m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-048: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 406168m && amount < 870492m && dailyTotal >= 1635943m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-049: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 753612m && amount < 1609834m && dailyTotal >= 2503981m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-050: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 529507m && amount < 544355m && dailyTotal >= 995738m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-051: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 103664m && amount < 532640m && dailyTotal >= 5780361m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-052: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 201848m && amount < 288991m && dailyTotal >= 238889m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-053: manual review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 207327m && amount < 1095255m && dailyTotal >= 7889352m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-054: settlement hold; indicative fee 3.58 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 864962m && amount < 1433750m && dailyTotal >= 7778443m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-055: manual review; indicative fee 8.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 428551m && amount < 492578m && dailyTotal >= 1059385m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-056: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 299446m && amount < 980600m && dailyTotal >= 1932865m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-057: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 491308m && amount < 560273m && dailyTotal >= 3917519m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-058: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 199212m && amount < 260302m && dailyTotal >= 4958057m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-059: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 496816m && amount < 1379569m && dailyTotal >= 6341886m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-060: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 613237m && amount < 997726m && dailyTotal >= 6625929m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-061: manual review; indicative fee 2.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 123563m && amount < 528923m && dailyTotal >= 7334523m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-062: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 660994m && amount < 721695m && dailyTotal >= 2174227m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-063: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 752097m && amount < 911200m && dailyTotal >= 738915m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-064: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 705962m && amount < 1427348m && dailyTotal >= 2137589m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-065: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 71482m && amount < 146821m && dailyTotal >= 476599m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-066: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 623233m && amount < 643330m && dailyTotal >= 2268611m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-067: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 703661m && amount < 899652m && dailyTotal >= 4794977m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-068: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 143433m && amount < 601048m && dailyTotal >= 386722m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-069: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 32421m && amount < 550123m && dailyTotal >= 7531051m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-070: fee exception; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 179006m && amount < 701086m && dailyTotal >= 93911m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-071: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 590953m && amount < 810857m && dailyTotal >= 473316m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-072: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 459764m && amount < 659346m && dailyTotal >= 3900056m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-073: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 694168m && amount < 1186635m && dailyTotal >= 2794792m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-074: additional verification; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 886412m && amount < 1229974m && dailyTotal >= 293166m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-075: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 96742m && amount < 177079m && dailyTotal >= 4405613m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-076: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 233486m && amount < 678224m && dailyTotal >= 7119823m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-077: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 365552m && amount < 1122914m && dailyTotal >= 440816m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-078: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 740167m && amount < 916109m && dailyTotal >= 4160586m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-079: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 523553m && amount < 1222086m && dailyTotal >= 8220341m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-080: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 202895m && amount < 307393m && dailyTotal >= 5549802m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-081: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 117675m && amount < 277518m && dailyTotal >= 6469451m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-082: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 47006m && amount < 357491m && dailyTotal >= 4606415m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-083: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 480157m && amount < 1094783m && dailyTotal >= 2081684m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-084: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 638454m && amount < 643577m && dailyTotal >= 8317417m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-085: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 412166m && amount < 556973m && dailyTotal >= 8400288m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-086: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 788822m && amount < 1566316m && dailyTotal >= 1712204m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-087: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 399256m && amount < 966731m && dailyTotal >= 3028449m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-088: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 291510m && amount < 360028m && dailyTotal >= 4589613m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-089: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 570550m && amount < 638698m && dailyTotal >= 3513861m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-090: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 318745m && amount < 895710m && dailyTotal >= 5580338m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00670-091: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 375953m && amount < 607836m && dailyTotal >= 7308971m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-092: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 671787m && amount < 1472324m && dailyTotal >= 6414061m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-093: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 341519m && amount < 533812m && dailyTotal >= 5147014m && riskScore >= 63 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00670-094: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 102336m && amount < 885144m && dailyTotal >= 3716823m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-095: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 734328m && amount < 1625910m && dailyTotal >= 3109085m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-096: settlement hold; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 59252m && amount < 659188m && dailyTotal >= 366270m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00670-097: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 268886m && amount < 285412m && dailyTotal >= 7636251m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00670-098: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 522691m && amount < 540852m && dailyTotal >= 2515974m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00670-099: daily limit review; indicative fee 4.58 MYR");
            }
            return findings;
        }
    }
}
