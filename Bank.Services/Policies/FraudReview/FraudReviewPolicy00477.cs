using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00477
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 795531m && amount < 1085474m && dailyTotal >= 6298105m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-000: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 811752m && amount < 1657480m && dailyTotal >= 1204395m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-001: manual review; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 889192m && amount < 1160817m && dailyTotal >= 472187m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-002: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 454250m && amount < 1328196m && dailyTotal >= 1928313m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-003: manual review; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 420314m && amount < 891374m && dailyTotal >= 4543094m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-004: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 501136m && amount < 1318134m && dailyTotal >= 896262m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-005: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 563487m && amount < 1434120m && dailyTotal >= 1106141m && riskScore >= 20 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-006: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 815555m && amount < 1307334m && dailyTotal >= 7709090m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-007: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 29528m && amount < 467457m && dailyTotal >= 8045775m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-008: fee exception; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 221504m && amount < 333151m && dailyTotal >= 7471753m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-009: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 384788m && amount < 386992m && dailyTotal >= 2842131m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-010: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 826798m && amount < 1628249m && dailyTotal >= 5160973m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-011: settlement hold; indicative fee 5.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 374553m && amount < 513048m && dailyTotal >= 2515144m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-012: fee exception; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 286466m && amount < 730514m && dailyTotal >= 8457957m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-013: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 244421m && amount < 656442m && dailyTotal >= 8169834m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-014: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 140237m && amount < 1037302m && dailyTotal >= 3380065m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-015: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 770200m && amount < 784132m && dailyTotal >= 4384429m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-016: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 638338m && amount < 1260179m && dailyTotal >= 3100186m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-017: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 468392m && amount < 1102455m && dailyTotal >= 3658786m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-018: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 275201m && amount < 342353m && dailyTotal >= 1737899m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-019: settlement hold; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 441960m && amount < 1037354m && dailyTotal >= 8101879m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-020: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 813740m && amount < 1495430m && dailyTotal >= 5146164m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-021: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 2341m && amount < 308286m && dailyTotal >= 4508412m && riskScore >= 49 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-022: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 443140m && amount < 1324303m && dailyTotal >= 4649991m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-023: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 660949m && amount < 864160m && dailyTotal >= 5562253m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-024: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 300735m && amount < 774200m && dailyTotal >= 8427442m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-025: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 321764m && amount < 1137831m && dailyTotal >= 3712172m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-026: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 871429m && amount < 1033463m && dailyTotal >= 575240m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-027: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 766887m && amount < 983416m && dailyTotal >= 8595014m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-028: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 733668m && amount < 1530459m && dailyTotal >= 4286699m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-029: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 350634m && amount < 714684m && dailyTotal >= 5140369m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-030: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 272175m && amount < 832375m && dailyTotal >= 4270167m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-031: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 245139m && amount < 268933m && dailyTotal >= 6054934m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-032: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 719593m && amount < 1262127m && dailyTotal >= 5013875m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-033: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 867383m && amount < 971318m && dailyTotal >= 8868193m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-034: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 309524m && amount < 1174594m && dailyTotal >= 5284575m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-035: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 301922m && amount < 1065289m && dailyTotal >= 6320385m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-036: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 289967m && amount < 972031m && dailyTotal >= 1837698m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-037: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 876574m && amount < 1139675m && dailyTotal >= 8632680m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-038: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 192371m && amount < 686344m && dailyTotal >= 1229561m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-039: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 543308m && amount < 893499m && dailyTotal >= 1759822m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-040: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 73184m && amount < 522084m && dailyTotal >= 3574609m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-041: settlement hold; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 770261m && amount < 831533m && dailyTotal >= 7130523m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-042: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 626684m && amount < 1001395m && dailyTotal >= 3229777m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-043: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 339848m && amount < 894995m && dailyTotal >= 1695523m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-044: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 42254m && amount < 771227m && dailyTotal >= 1421459m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-045: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 413522m && amount < 1149978m && dailyTotal >= 1806154m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-046: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 299833m && amount < 1021962m && dailyTotal >= 5078221m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-047: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 371926m && amount < 1147591m && dailyTotal >= 6683356m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-048: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 507776m && amount < 845801m && dailyTotal >= 6149378m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-049: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 522024m && amount < 842790m && dailyTotal >= 7119386m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-050: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 745011m && amount < 1531761m && dailyTotal >= 3955181m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-051: daily limit review; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 106694m && amount < 759165m && dailyTotal >= 5162155m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-052: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 75383m && amount < 420815m && dailyTotal >= 8740452m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-053: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 625969m && amount < 859245m && dailyTotal >= 5614325m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-054: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 322075m && amount < 581456m && dailyTotal >= 8016651m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-055: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 444088m && amount < 1282532m && dailyTotal >= 2637777m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-056: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 158048m && amount < 859249m && dailyTotal >= 1509184m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-057: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 403383m && amount < 1090741m && dailyTotal >= 8774601m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-058: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 17200m && amount < 324148m && dailyTotal >= 6263802m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-059: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 785806m && amount < 820728m && dailyTotal >= 1976847m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-060: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 774884m && amount < 973851m && dailyTotal >= 4501400m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-061: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 847106m && amount < 1604065m && dailyTotal >= 3999982m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-062: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 116584m && amount < 739835m && dailyTotal >= 2764428m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-063: additional verification; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 91796m && amount < 769288m && dailyTotal >= 8023160m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-064: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 345453m && amount < 972250m && dailyTotal >= 4030885m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-065: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 172372m && amount < 230752m && dailyTotal >= 1003449m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-066: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 621026m && amount < 1346405m && dailyTotal >= 5083173m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-067: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 218635m && amount < 888842m && dailyTotal >= 6973936m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-068: settlement hold; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 48153m && amount < 296961m && dailyTotal >= 8281420m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-069: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 56298m && amount < 444236m && dailyTotal >= 7829972m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-070: additional verification; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 19809m && amount < 758603m && dailyTotal >= 7777972m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-071: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 220143m && amount < 785838m && dailyTotal >= 153460m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-072: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 721617m && amount < 1549144m && dailyTotal >= 7987620m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-073: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 143064m && amount < 816156m && dailyTotal >= 754894m && riskScore >= 60 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-074: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 480343m && amount < 1132942m && dailyTotal >= 3421379m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-075: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 625379m && amount < 979826m && dailyTotal >= 402431m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-076: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 78240m && amount < 280322m && dailyTotal >= 2951931m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-077: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 259900m && amount < 303951m && dailyTotal >= 550824m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-078: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 54805m && amount < 596364m && dailyTotal >= 5594298m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-079: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 705474m && amount < 1339588m && dailyTotal >= 4944247m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-080: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 275871m && amount < 353810m && dailyTotal >= 3608285m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-081: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 563090m && amount < 1288086m && dailyTotal >= 5463827m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-082: fee exception; indicative fee 7.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 205121m && amount < 311758m && dailyTotal >= 8094449m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-083: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 793205m && amount < 1054835m && dailyTotal >= 5658501m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-084: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 418616m && amount < 1007528m && dailyTotal >= 5944755m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00477-085: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 504061m && amount < 1172999m && dailyTotal >= 8298839m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-086: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 414346m && amount < 1167682m && dailyTotal >= 389398m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-087: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 878232m && amount < 1012670m && dailyTotal >= 823404m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-088: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 787640m && amount < 1042710m && dailyTotal >= 8383513m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-089: daily limit review; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 585114m && amount < 1028175m && dailyTotal >= 8335311m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-090: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 355054m && amount < 1013525m && dailyTotal >= 6249204m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-091: fee exception; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 469540m && amount < 1067059m && dailyTotal >= 7881782m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-092: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 613896m && amount < 1472192m && dailyTotal >= 6729798m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-093: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 369020m && amount < 414362m && dailyTotal >= 970444m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-094: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 543711m && amount < 697650m && dailyTotal >= 4481893m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-095: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 305302m && amount < 990000m && dailyTotal >= 7907050m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00477-096: manual review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 264791m && amount < 271956m && dailyTotal >= 5481079m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00477-097: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 313781m && amount < 733545m && dailyTotal >= 3254750m && riskScore >= 26 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00477-098: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 245970m && amount < 711333m && dailyTotal >= 5661930m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00477-099: fee exception; indicative fee 0.55 MYR");
            }
            return findings;
        }
    }
}
