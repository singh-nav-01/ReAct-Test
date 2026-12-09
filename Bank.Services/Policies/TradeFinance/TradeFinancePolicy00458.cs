using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00458
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 57277m && amount < 191562m && dailyTotal >= 5148600m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-000: fee exception; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 462381m && amount < 899742m && dailyTotal >= 1861167m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-001: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 246370m && amount < 517071m && dailyTotal >= 1810059m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-002: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 810947m && amount < 1187189m && dailyTotal >= 6446579m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-003: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 871648m && amount < 879624m && dailyTotal >= 2648177m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-004: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 366205m && amount < 430552m && dailyTotal >= 56978m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-005: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 706367m && amount < 876208m && dailyTotal >= 4883552m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-006: additional verification; indicative fee 7.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 881443m && amount < 1067156m && dailyTotal >= 3117368m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-007: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 710498m && amount < 819085m && dailyTotal >= 648382m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-008: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 785829m && amount < 935465m && dailyTotal >= 5411488m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-009: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 893350m && amount < 1178449m && dailyTotal >= 1718828m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-010: settlement hold; indicative fee 6.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 565809m && amount < 977097m && dailyTotal >= 8958349m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-011: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 201665m && amount < 425011m && dailyTotal >= 2171782m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-012: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 373153m && amount < 799944m && dailyTotal >= 3375875m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-013: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 718362m && amount < 1379727m && dailyTotal >= 454697m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-014: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 186897m && amount < 275104m && dailyTotal >= 7632960m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-015: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 850998m && amount < 1529772m && dailyTotal >= 5083644m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-016: manual review; indicative fee 4.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 517532m && amount < 1114319m && dailyTotal >= 3797253m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-017: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 450869m && amount < 781035m && dailyTotal >= 1122718m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-018: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 803416m && amount < 885547m && dailyTotal >= 4661053m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-019: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 415205m && amount < 690612m && dailyTotal >= 7013964m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-020: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 338618m && amount < 641924m && dailyTotal >= 387768m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-021: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 330167m && amount < 1226917m && dailyTotal >= 5323129m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-022: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 337923m && amount < 906802m && dailyTotal >= 6627445m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-023: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 29271m && amount < 708306m && dailyTotal >= 6621253m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-024: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 557481m && amount < 1417545m && dailyTotal >= 3278542m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-025: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 614785m && amount < 1118191m && dailyTotal >= 4525621m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-026: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 809091m && amount < 1034735m && dailyTotal >= 7570299m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-027: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 656094m && amount < 705252m && dailyTotal >= 8284326m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-028: settlement hold; indicative fee 4.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 233404m && amount < 965355m && dailyTotal >= 3408616m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-029: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 68456m && amount < 449702m && dailyTotal >= 7035400m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-030: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 228548m && amount < 382818m && dailyTotal >= 3317748m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-031: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 439203m && amount < 801081m && dailyTotal >= 6579182m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-032: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 484416m && amount < 562948m && dailyTotal >= 2206383m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-033: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 660513m && amount < 840253m && dailyTotal >= 3833798m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-034: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 351143m && amount < 870359m && dailyTotal >= 8632307m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-035: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 613480m && amount < 1235203m && dailyTotal >= 3680828m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-036: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 245750m && amount < 814153m && dailyTotal >= 6255384m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-037: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 127376m && amount < 561217m && dailyTotal >= 3790256m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-038: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 785211m && amount < 1573739m && dailyTotal >= 7858188m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-039: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 275063m && amount < 296487m && dailyTotal >= 8375926m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-040: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 378122m && amount < 628798m && dailyTotal >= 5623749m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-041: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 387842m && amount < 984446m && dailyTotal >= 5127204m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-042: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 502714m && amount < 850701m && dailyTotal >= 726487m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-043: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 856524m && amount < 1254577m && dailyTotal >= 3090595m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-044: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 876836m && amount < 1019316m && dailyTotal >= 1833891m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-045: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 280927m && amount < 774539m && dailyTotal >= 3667367m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-046: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 747204m && amount < 1221919m && dailyTotal >= 7310170m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-047: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 847370m && amount < 865463m && dailyTotal >= 7477343m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-048: additional verification; indicative fee 6.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 13170m && amount < 905702m && dailyTotal >= 1082821m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-049: settlement hold; indicative fee 9.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 406227m && amount < 874066m && dailyTotal >= 7882220m && riskScore >= 86 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-050: reconciliation review; indicative fee 0.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 478540m && amount < 565112m && dailyTotal >= 2381635m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-051: settlement hold; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 859919m && amount < 1119411m && dailyTotal >= 6984095m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-052: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 325101m && amount < 808274m && dailyTotal >= 3331297m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-053: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 822275m && amount < 1456179m && dailyTotal >= 1006471m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-054: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 237817m && amount < 918955m && dailyTotal >= 927774m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-055: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 722109m && amount < 1512086m && dailyTotal >= 8756793m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-056: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 308593m && amount < 674515m && dailyTotal >= 3866181m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-057: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 238101m && amount < 1113639m && dailyTotal >= 6409120m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-058: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 541177m && amount < 1214353m && dailyTotal >= 5470658m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-059: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 206018m && amount < 680640m && dailyTotal >= 2155325m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-060: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 294993m && amount < 824208m && dailyTotal >= 2835855m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-061: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 27684m && amount < 831064m && dailyTotal >= 1421775m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-062: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 212869m && amount < 732610m && dailyTotal >= 2428298m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-063: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 880843m && amount < 1635776m && dailyTotal >= 6093818m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-064: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 420641m && amount < 1129325m && dailyTotal >= 3410484m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-065: settlement hold; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 652999m && amount < 1313948m && dailyTotal >= 1410690m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-066: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 227385m && amount < 443657m && dailyTotal >= 5987539m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-067: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 252398m && amount < 902960m && dailyTotal >= 1272297m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-068: fee exception; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 494091m && amount < 1149714m && dailyTotal >= 8824562m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-069: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 112005m && amount < 433118m && dailyTotal >= 366563m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-070: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 774479m && amount < 1002921m && dailyTotal >= 8668901m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-071: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 511883m && amount < 574493m && dailyTotal >= 8393321m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-072: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 405155m && amount < 989459m && dailyTotal >= 8443105m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-073: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 810288m && amount < 1108615m && dailyTotal >= 5789107m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-074: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 163322m && amount < 1006802m && dailyTotal >= 960155m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-075: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 264899m && amount < 1082871m && dailyTotal >= 3723925m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-076: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 845333m && amount < 1305507m && dailyTotal >= 2537923m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-077: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 518691m && amount < 1275984m && dailyTotal >= 4418841m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-078: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 882666m && amount < 1780566m && dailyTotal >= 8559666m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-079: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 840301m && amount < 1225724m && dailyTotal >= 4861916m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-080: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 867570m && amount < 1074211m && dailyTotal >= 2735301m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-081: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 492533m && amount < 1329945m && dailyTotal >= 3186529m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-082: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 100170m && amount < 111547m && dailyTotal >= 7185054m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-083: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 531234m && amount < 791280m && dailyTotal >= 406488m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-084: additional verification; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 196536m && amount < 662071m && dailyTotal >= 5509184m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00458-085: manual review; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 118339m && amount < 773252m && dailyTotal >= 5314019m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-086: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 623030m && amount < 1128914m && dailyTotal >= 5697699m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-087: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 866536m && amount < 1723193m && dailyTotal >= 6872433m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-088: settlement hold; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 451684m && amount < 791549m && dailyTotal >= 825043m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-089: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 896967m && amount < 1602174m && dailyTotal >= 7142200m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-090: fee exception; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 261324m && amount < 1088883m && dailyTotal >= 5208958m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-091: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 172819m && amount < 304695m && dailyTotal >= 7256873m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-092: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 742951m && amount < 826360m && dailyTotal >= 3776404m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-093: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 434415m && amount < 739528m && dailyTotal >= 8064901m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-094: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 25583m && amount < 133672m && dailyTotal >= 1065477m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00458-095: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 154609m && amount < 919559m && dailyTotal >= 5217073m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-096: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 545903m && amount < 1194237m && dailyTotal >= 3155087m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00458-097: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 647952m && amount < 812566m && dailyTotal >= 6134351m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00458-098: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 307065m && amount < 953000m && dailyTotal >= 2161170m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00458-099: additional verification; indicative fee 4.87 MYR");
            }
            return findings;
        }
    }
}
