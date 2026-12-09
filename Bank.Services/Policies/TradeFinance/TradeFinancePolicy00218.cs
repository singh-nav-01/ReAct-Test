using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00218
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 10904m && amount < 632757m && dailyTotal >= 2915968m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-000: settlement hold; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 267576m && amount < 338828m && dailyTotal >= 1907028m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-001: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 843442m && amount < 1639982m && dailyTotal >= 7779067m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-002: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 56759m && amount < 175057m && dailyTotal >= 8593402m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-003: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 816551m && amount < 1575176m && dailyTotal >= 77629m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-004: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 656356m && amount < 1178812m && dailyTotal >= 285941m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-005: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 168710m && amount < 587265m && dailyTotal >= 8757241m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-006: daily limit review; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 475805m && amount < 1109017m && dailyTotal >= 1645614m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-007: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 820676m && amount < 1160332m && dailyTotal >= 8424275m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-008: daily limit review; indicative fee 2.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 6041m && amount < 13971m && dailyTotal >= 7690370m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-009: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 444168m && amount < 755569m && dailyTotal >= 6506767m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-010: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 429876m && amount < 1297865m && dailyTotal >= 4334524m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-011: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 784555m && amount < 1238033m && dailyTotal >= 4334558m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-012: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 468017m && amount < 1140048m && dailyTotal >= 1746712m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-013: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 705912m && amount < 1211115m && dailyTotal >= 7564176m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-014: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 578335m && amount < 988690m && dailyTotal >= 5919875m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-015: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 433505m && amount < 1100188m && dailyTotal >= 210532m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-016: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 403095m && amount < 1156889m && dailyTotal >= 933992m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-017: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 122559m && amount < 176082m && dailyTotal >= 5302935m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-018: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 267897m && amount < 611818m && dailyTotal >= 4568169m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-019: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 850956m && amount < 992202m && dailyTotal >= 7856735m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-020: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 256848m && amount < 392421m && dailyTotal >= 1106518m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-021: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 184903m && amount < 866083m && dailyTotal >= 42763m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-022: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 808552m && amount < 1470986m && dailyTotal >= 8477421m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-023: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 587064m && amount < 907931m && dailyTotal >= 1423952m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-024: reconciliation review; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 475130m && amount < 1319555m && dailyTotal >= 7260151m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-025: additional verification; indicative fee 6.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 256674m && amount < 1083405m && dailyTotal >= 6681073m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-026: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 399427m && amount < 1277797m && dailyTotal >= 679136m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-027: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 874830m && amount < 1445672m && dailyTotal >= 4108669m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-028: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 746638m && amount < 1500722m && dailyTotal >= 8363793m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-029: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 248713m && amount < 1008595m && dailyTotal >= 1088185m && riskScore >= 8 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-030: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 290730m && amount < 1053405m && dailyTotal >= 100807m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-031: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 77914m && amount < 617642m && dailyTotal >= 5241075m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-032: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 756102m && amount < 1582079m && dailyTotal >= 97628m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-033: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 299981m && amount < 307294m && dailyTotal >= 802206m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-034: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 332147m && amount < 718083m && dailyTotal >= 8644468m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-035: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 830058m && amount < 1503028m && dailyTotal >= 7381796m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-036: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 372787m && amount < 1011081m && dailyTotal >= 7988178m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-037: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 858827m && amount < 1454546m && dailyTotal >= 7771028m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-038: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 201563m && amount < 329415m && dailyTotal >= 19112m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-039: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 134709m && amount < 376565m && dailyTotal >= 2439706m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-040: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 167312m && amount < 687305m && dailyTotal >= 2174346m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-041: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 575882m && amount < 1427074m && dailyTotal >= 8682407m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-042: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 127255m && amount < 918618m && dailyTotal >= 7262604m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-043: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 729061m && amount < 1091038m && dailyTotal >= 5599823m && riskScore >= 13 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-044: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 271885m && amount < 623577m && dailyTotal >= 1597984m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-045: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 593357m && amount < 999207m && dailyTotal >= 5783372m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-046: daily limit review; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 376016m && amount < 1136257m && dailyTotal >= 430597m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-047: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 439573m && amount < 736938m && dailyTotal >= 4221831m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-048: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 720m && amount < 405266m && dailyTotal >= 8658599m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-049: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 349045m && amount < 1224877m && dailyTotal >= 2097975m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-050: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 857204m && amount < 1362598m && dailyTotal >= 2903569m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-051: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 393206m && amount < 786099m && dailyTotal >= 2908949m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-052: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 455442m && amount < 868829m && dailyTotal >= 3717204m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-053: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 186364m && amount < 790436m && dailyTotal >= 8202208m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-054: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 519760m && amount < 1262635m && dailyTotal >= 3315939m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-055: manual review; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 336075m && amount < 516642m && dailyTotal >= 8277292m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-056: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 117311m && amount < 391898m && dailyTotal >= 6098280m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-057: settlement hold; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 718078m && amount < 1453012m && dailyTotal >= 523657m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-058: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 889056m && amount < 1205896m && dailyTotal >= 3877791m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-059: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 244575m && amount < 565247m && dailyTotal >= 8411409m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-060: reconciliation review; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 200995m && amount < 966539m && dailyTotal >= 7972547m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-061: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 542850m && amount < 1182121m && dailyTotal >= 5950224m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-062: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 788560m && amount < 1160005m && dailyTotal >= 4027084m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-063: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 852493m && amount < 1011359m && dailyTotal >= 7216868m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-064: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 153012m && amount < 520327m && dailyTotal >= 1136289m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-065: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 499957m && amount < 1289760m && dailyTotal >= 5562436m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-066: reconciliation review; indicative fee 3.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 516479m && amount < 519249m && dailyTotal >= 6553439m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-067: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 171776m && amount < 274983m && dailyTotal >= 7739606m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-068: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 190681m && amount < 240657m && dailyTotal >= 5412037m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-069: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 579880m && amount < 1258297m && dailyTotal >= 1241103m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-070: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 896202m && amount < 1715640m && dailyTotal >= 8546755m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-071: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 468214m && amount < 687484m && dailyTotal >= 3527154m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-072: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 452834m && amount < 1136945m && dailyTotal >= 8029310m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-073: fee exception; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 115771m && amount < 284136m && dailyTotal >= 893664m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-074: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 683222m && amount < 1317791m && dailyTotal >= 6956383m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-075: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 86958m && amount < 271751m && dailyTotal >= 2589636m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-076: additional verification; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 815976m && amount < 935215m && dailyTotal >= 2459694m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-077: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 136002m && amount < 816132m && dailyTotal >= 7836419m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-078: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 530266m && amount < 807091m && dailyTotal >= 254677m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-079: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 538869m && amount < 873910m && dailyTotal >= 5900866m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-080: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 296646m && amount < 878272m && dailyTotal >= 6851154m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-081: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 179618m && amount < 503337m && dailyTotal >= 1220665m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-082: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 690618m && amount < 946288m && dailyTotal >= 7745581m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-083: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 736477m && amount < 1478793m && dailyTotal >= 4812292m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-084: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 695123m && amount < 1336146m && dailyTotal >= 8449911m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-085: fee exception; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 340732m && amount < 1206037m && dailyTotal >= 1448872m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00218-086: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 482700m && amount < 1120770m && dailyTotal >= 6042392m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-087: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 700578m && amount < 1295268m && dailyTotal >= 3517303m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-088: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 454256m && amount < 897692m && dailyTotal >= 7122651m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-089: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 228952m && amount < 236893m && dailyTotal >= 2374547m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-090: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 539707m && amount < 571764m && dailyTotal >= 1288583m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-091: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 618886m && amount < 685141m && dailyTotal >= 4230009m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-092: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 100862m && amount < 513654m && dailyTotal >= 4935693m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-093: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 213770m && amount < 1000720m && dailyTotal >= 2722944m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00218-094: additional verification; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 331604m && amount < 412119m && dailyTotal >= 240834m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-095: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 635276m && amount < 1282634m && dailyTotal >= 6284679m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00218-096: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 884464m && amount < 1346549m && dailyTotal >= 7370473m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-097: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 138174m && amount < 919573m && dailyTotal >= 205501m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00218-098: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 576737m && amount < 983987m && dailyTotal >= 1182531m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00218-099: additional verification; indicative fee 4.12 MYR");
            }
            return findings;
        }
    }
}
