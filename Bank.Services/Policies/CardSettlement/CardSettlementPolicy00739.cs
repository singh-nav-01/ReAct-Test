using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00739
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 718616m && amount < 1392306m && dailyTotal >= 4794315m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-000: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 211920m && amount < 593964m && dailyTotal >= 8413914m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-001: reconciliation review; indicative fee 1.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 772988m && amount < 1307731m && dailyTotal >= 2059651m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-002: settlement hold; indicative fee 4.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 719628m && amount < 1430450m && dailyTotal >= 8377395m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-003: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 860448m && amount < 1743165m && dailyTotal >= 8570153m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-004: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 316532m && amount < 996202m && dailyTotal >= 8678022m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-005: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 625684m && amount < 1413383m && dailyTotal >= 422680m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-006: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 416718m && amount < 1255894m && dailyTotal >= 7928924m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-007: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 196557m && amount < 408017m && dailyTotal >= 2754589m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-008: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 300829m && amount < 955524m && dailyTotal >= 4241881m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-009: manual review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 191695m && amount < 944154m && dailyTotal >= 7343512m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-010: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 848504m && amount < 1503512m && dailyTotal >= 361431m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-011: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 703712m && amount < 1048773m && dailyTotal >= 2007037m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-012: manual review; indicative fee 3.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 717903m && amount < 966409m && dailyTotal >= 541155m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-013: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 712126m && amount < 1315083m && dailyTotal >= 4142201m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-014: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 671123m && amount < 809045m && dailyTotal >= 6943327m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-015: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 521082m && amount < 576453m && dailyTotal >= 7488314m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-016: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 176668m && amount < 652223m && dailyTotal >= 6345343m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-017: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 311750m && amount < 528851m && dailyTotal >= 1568584m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-018: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 472451m && amount < 616859m && dailyTotal >= 2805387m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-019: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 515586m && amount < 1366775m && dailyTotal >= 6196864m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-020: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 166944m && amount < 908571m && dailyTotal >= 6155226m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-021: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 889629m && amount < 1103643m && dailyTotal >= 6274821m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-022: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 307417m && amount < 562725m && dailyTotal >= 8585330m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-023: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 393195m && amount < 724185m && dailyTotal >= 1864990m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-024: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 83812m && amount < 512542m && dailyTotal >= 7877448m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-025: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 60662m && amount < 767894m && dailyTotal >= 7393233m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-026: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 489883m && amount < 600928m && dailyTotal >= 6364281m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-027: daily limit review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 759925m && amount < 1479531m && dailyTotal >= 5083078m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-028: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 20021m && amount < 103709m && dailyTotal >= 6376411m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-029: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 152264m && amount < 470482m && dailyTotal >= 2709826m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-030: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 249077m && amount < 446678m && dailyTotal >= 6434034m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-031: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 147330m && amount < 264376m && dailyTotal >= 5069418m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-032: reconciliation review; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 769111m && amount < 1396863m && dailyTotal >= 389960m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-033: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 455547m && amount < 870048m && dailyTotal >= 7681513m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-034: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 636973m && amount < 1014369m && dailyTotal >= 4090076m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-035: manual review; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 388747m && amount < 900005m && dailyTotal >= 1511307m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-036: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 118341m && amount < 410551m && dailyTotal >= 7737360m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-037: settlement hold; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 345539m && amount < 383736m && dailyTotal >= 442383m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-038: reconciliation review; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 884868m && amount < 1542665m && dailyTotal >= 5305456m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-039: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 650416m && amount < 1227932m && dailyTotal >= 5605130m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-040: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 665248m && amount < 1216629m && dailyTotal >= 3820500m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-041: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 292362m && amount < 939234m && dailyTotal >= 7848930m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-042: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 1111m && amount < 378073m && dailyTotal >= 825570m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-043: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 297742m && amount < 1144647m && dailyTotal >= 5853502m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-044: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 484801m && amount < 807074m && dailyTotal >= 5831687m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-045: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 499521m && amount < 1189248m && dailyTotal >= 262709m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-046: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 423896m && amount < 1187284m && dailyTotal >= 3089811m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-047: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 105476m && amount < 154779m && dailyTotal >= 870633m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-048: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 784106m && amount < 1287178m && dailyTotal >= 4575829m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-049: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 336994m && amount < 722811m && dailyTotal >= 6399096m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-050: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 272121m && amount < 352360m && dailyTotal >= 4983757m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-051: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 282203m && amount < 545512m && dailyTotal >= 3642991m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-052: settlement hold; indicative fee 1.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 671500m && amount < 801916m && dailyTotal >= 8921530m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-053: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 299985m && amount < 349420m && dailyTotal >= 1248270m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-054: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 93820m && amount < 540610m && dailyTotal >= 2895933m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-055: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 679040m && amount < 1228540m && dailyTotal >= 1536664m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-056: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 517906m && amount < 889701m && dailyTotal >= 7063680m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-057: settlement hold; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 42551m && amount < 791448m && dailyTotal >= 5243123m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-058: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 47654m && amount < 900813m && dailyTotal >= 2012461m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-059: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 813518m && amount < 1337423m && dailyTotal >= 4463010m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-060: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 156349m && amount < 260180m && dailyTotal >= 1935733m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-061: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 727450m && amount < 1462744m && dailyTotal >= 8085407m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-062: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 499521m && amount < 1098645m && dailyTotal >= 6625975m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-063: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 49520m && amount < 447885m && dailyTotal >= 8912476m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-064: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 421510m && amount < 686018m && dailyTotal >= 932118m && riskScore >= 8 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-065: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 549687m && amount < 966323m && dailyTotal >= 5408347m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-066: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 135465m && amount < 866470m && dailyTotal >= 3490072m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-067: reconciliation review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 422665m && amount < 467203m && dailyTotal >= 8329400m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-068: settlement hold; indicative fee 8.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 284270m && amount < 1065978m && dailyTotal >= 6344988m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-069: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 670398m && amount < 1239166m && dailyTotal >= 7581865m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-070: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 870342m && amount < 1323629m && dailyTotal >= 3438838m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-071: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 675622m && amount < 1459380m && dailyTotal >= 595203m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-072: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 848665m && amount < 1714156m && dailyTotal >= 7625159m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-073: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 465095m && amount < 1229322m && dailyTotal >= 6143471m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-074: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 712908m && amount < 1581191m && dailyTotal >= 5053558m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-075: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 543611m && amount < 818207m && dailyTotal >= 277808m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-076: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 808993m && amount < 1439323m && dailyTotal >= 6974975m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-077: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 416972m && amount < 833917m && dailyTotal >= 3104139m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-078: settlement hold; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 107682m && amount < 690497m && dailyTotal >= 2525110m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-079: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 543272m && amount < 1162487m && dailyTotal >= 4369444m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-080: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 276265m && amount < 992676m && dailyTotal >= 2723082m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-081: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 156162m && amount < 640332m && dailyTotal >= 4199123m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-082: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 43185m && amount < 892125m && dailyTotal >= 5046496m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-083: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 195865m && amount < 486347m && dailyTotal >= 4719540m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-084: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 120318m && amount < 908816m && dailyTotal >= 3588556m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-085: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 52871m && amount < 129800m && dailyTotal >= 1371848m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00739-086: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 693919m && amount < 824543m && dailyTotal >= 8178440m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-087: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 663196m && amount < 797556m && dailyTotal >= 3335795m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-088: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 307667m && amount < 883559m && dailyTotal >= 2092368m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-089: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 808565m && amount < 1653568m && dailyTotal >= 6570137m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-090: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 549156m && amount < 953138m && dailyTotal >= 1583566m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-091: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 821254m && amount < 904472m && dailyTotal >= 7308497m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00739-092: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 871540m && amount < 1365393m && dailyTotal >= 7682645m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-093: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 399080m && amount < 1081060m && dailyTotal >= 5677330m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-094: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 685685m && amount < 1210199m && dailyTotal >= 7027475m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-095: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 279369m && amount < 691823m && dailyTotal >= 5912352m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00739-096: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 63973m && amount < 456977m && dailyTotal >= 1420910m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-097: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 591796m && amount < 1078903m && dailyTotal >= 4670518m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00739-098: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 74706m && amount < 142231m && dailyTotal >= 4422584m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00739-099: reconciliation review; indicative fee 6.65 MYR");
            }
            return findings;
        }
    }
}
