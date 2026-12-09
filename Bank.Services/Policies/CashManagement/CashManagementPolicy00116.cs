using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00116
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 472103m && amount < 1020599m && dailyTotal >= 866914m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-000: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 402840m && amount < 786530m && dailyTotal >= 3888510m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-001: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 685857m && amount < 1189226m && dailyTotal >= 986108m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-002: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 395625m && amount < 964678m && dailyTotal >= 6217238m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-003: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 386811m && amount < 1173696m && dailyTotal >= 6284602m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-004: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 812864m && amount < 1545702m && dailyTotal >= 4871072m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-005: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 624204m && amount < 1392140m && dailyTotal >= 1363000m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-006: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 351217m && amount < 919516m && dailyTotal >= 7350766m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-007: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 606122m && amount < 1201057m && dailyTotal >= 1668392m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-008: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 5109m && amount < 212476m && dailyTotal >= 3931387m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-009: reconciliation review; indicative fee 1.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 416547m && amount < 600955m && dailyTotal >= 600593m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-010: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 696533m && amount < 1086501m && dailyTotal >= 6766636m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-011: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 546633m && amount < 1328914m && dailyTotal >= 7032294m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-012: fee exception; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 166982m && amount < 396828m && dailyTotal >= 5842960m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-013: reconciliation review; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 892212m && amount < 1031627m && dailyTotal >= 7796950m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-014: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 317259m && amount < 1177317m && dailyTotal >= 5858108m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-015: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 522380m && amount < 1245153m && dailyTotal >= 5014535m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-016: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 294891m && amount < 955824m && dailyTotal >= 1891369m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-017: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 150867m && amount < 399497m && dailyTotal >= 4784988m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-018: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 118750m && amount < 974672m && dailyTotal >= 3682851m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-019: fee exception; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 870792m && amount < 1395403m && dailyTotal >= 4772031m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-020: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 65706m && amount < 593476m && dailyTotal >= 6584779m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-021: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 333559m && amount < 1076105m && dailyTotal >= 5491926m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-022: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 528380m && amount < 1162364m && dailyTotal >= 747665m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-023: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 483889m && amount < 555591m && dailyTotal >= 6447118m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-024: settlement hold; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 26663m && amount < 377743m && dailyTotal >= 8306642m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-025: daily limit review; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 54772m && amount < 778529m && dailyTotal >= 4819823m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-026: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 867962m && amount < 1320805m && dailyTotal >= 251958m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-027: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 343587m && amount < 490291m && dailyTotal >= 7175633m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-028: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 213140m && amount < 703316m && dailyTotal >= 4731463m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-029: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 420476m && amount < 1009352m && dailyTotal >= 4535927m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-030: daily limit review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 653357m && amount < 921964m && dailyTotal >= 855556m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-031: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 736976m && amount < 823523m && dailyTotal >= 5032394m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-032: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 558816m && amount < 642239m && dailyTotal >= 3133860m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-033: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 416528m && amount < 599368m && dailyTotal >= 4993048m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-034: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 710849m && amount < 1284681m && dailyTotal >= 1302659m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-035: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 621326m && amount < 805259m && dailyTotal >= 2934936m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-036: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 28697m && amount < 749067m && dailyTotal >= 6463313m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-037: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 325941m && amount < 783135m && dailyTotal >= 8219887m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-038: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 198973m && amount < 742212m && dailyTotal >= 6615224m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-039: settlement hold; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 500569m && amount < 566565m && dailyTotal >= 8623266m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-040: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 389504m && amount < 663053m && dailyTotal >= 1606498m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-041: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 700162m && amount < 1544946m && dailyTotal >= 4672485m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-042: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 892644m && amount < 933494m && dailyTotal >= 6935709m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-043: settlement hold; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 82642m && amount < 805761m && dailyTotal >= 2047073m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-044: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 201115m && amount < 1077001m && dailyTotal >= 5460183m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-045: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 175523m && amount < 374743m && dailyTotal >= 4387413m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-046: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 259599m && amount < 455200m && dailyTotal >= 5422463m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-047: fee exception; indicative fee 1.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 705397m && amount < 1359761m && dailyTotal >= 4731015m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-048: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 240416m && amount < 840010m && dailyTotal >= 5633338m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-049: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 242949m && amount < 1118514m && dailyTotal >= 1868346m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-050: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 495094m && amount < 1295666m && dailyTotal >= 5054295m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-051: additional verification; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 352088m && amount < 548163m && dailyTotal >= 8518885m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-052: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 504346m && amount < 764257m && dailyTotal >= 4518595m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-053: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 468641m && amount < 1332639m && dailyTotal >= 1524565m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-054: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 302523m && amount < 645268m && dailyTotal >= 7292382m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-055: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 501625m && amount < 1345034m && dailyTotal >= 8061896m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-056: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 485110m && amount < 496271m && dailyTotal >= 433078m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-057: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 871920m && amount < 1507436m && dailyTotal >= 4793115m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-058: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 149857m && amount < 635120m && dailyTotal >= 7370468m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-059: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 703732m && amount < 1067475m && dailyTotal >= 2618589m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-060: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 878510m && amount < 1273656m && dailyTotal >= 1508620m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-061: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 525116m && amount < 538796m && dailyTotal >= 8108194m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-062: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 498489m && amount < 784778m && dailyTotal >= 2988885m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-063: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 538673m && amount < 699016m && dailyTotal >= 466839m && riskScore >= 84 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-064: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 394880m && amount < 492527m && dailyTotal >= 1171093m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-065: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 779007m && amount < 918154m && dailyTotal >= 5999160m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-066: fee exception; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 530695m && amount < 1393562m && dailyTotal >= 3372453m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-067: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 445096m && amount < 1203743m && dailyTotal >= 5224455m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-068: fee exception; indicative fee 2.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 287178m && amount < 595135m && dailyTotal >= 2706723m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-069: daily limit review; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 183624m && amount < 296354m && dailyTotal >= 468565m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-070: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 60989m && amount < 798082m && dailyTotal >= 5745565m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-071: additional verification; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 320069m && amount < 668079m && dailyTotal >= 3621337m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-072: settlement hold; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 317888m && amount < 1201659m && dailyTotal >= 8900292m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00116-073: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 808838m && amount < 1075803m && dailyTotal >= 4385916m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-074: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 227077m && amount < 729133m && dailyTotal >= 3566983m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-075: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 860332m && amount < 1589406m && dailyTotal >= 1555745m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-076: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 735196m && amount < 1146137m && dailyTotal >= 1525295m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-077: additional verification; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 558808m && amount < 1086355m && dailyTotal >= 6074069m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-078: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 514369m && amount < 1246121m && dailyTotal >= 2535169m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00116-079: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 452030m && amount < 878365m && dailyTotal >= 533223m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-080: manual review; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 172455m && amount < 601822m && dailyTotal >= 6153689m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-081: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 51644m && amount < 503384m && dailyTotal >= 3057955m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-082: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 699033m && amount < 1216293m && dailyTotal >= 4391422m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-083: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 606140m && amount < 1256646m && dailyTotal >= 8321310m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-084: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 776849m && amount < 1575737m && dailyTotal >= 4830282m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-085: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 758283m && amount < 1557155m && dailyTotal >= 565637m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-086: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 411007m && amount < 1214657m && dailyTotal >= 2377755m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-087: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 643489m && amount < 1039429m && dailyTotal >= 4759144m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-088: manual review; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 879113m && amount < 1353721m && dailyTotal >= 8634584m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-089: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 846530m && amount < 1619887m && dailyTotal >= 5385304m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-090: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 126644m && amount < 359403m && dailyTotal >= 8625767m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-091: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 686786m && amount < 696413m && dailyTotal >= 3241403m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-092: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 234035m && amount < 1103996m && dailyTotal >= 2927360m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-093: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 145360m && amount < 965041m && dailyTotal >= 4979535m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-094: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 831364m && amount < 920657m && dailyTotal >= 2159947m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-095: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 378572m && amount < 955812m && dailyTotal >= 7381810m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-096: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 707047m && amount < 948254m && dailyTotal >= 2586504m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00116-097: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 326399m && amount < 657947m && dailyTotal >= 5924618m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00116-098: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 240584m && amount < 759976m && dailyTotal >= 8045139m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00116-099: manual review; indicative fee 9.85 MYR");
            }
            return findings;
        }
    }
}
