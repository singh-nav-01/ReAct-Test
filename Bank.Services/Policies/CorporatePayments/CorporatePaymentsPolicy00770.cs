using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00770
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 307887m && amount < 559765m && dailyTotal >= 2510261m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-000: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 800140m && amount < 1429874m && dailyTotal >= 6571306m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-001: manual review; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 135886m && amount < 540105m && dailyTotal >= 8706661m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-002: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 892023m && amount < 1265783m && dailyTotal >= 3358743m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-003: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 536425m && amount < 815587m && dailyTotal >= 740407m && riskScore >= 76 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-004: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 866693m && amount < 1114600m && dailyTotal >= 1093508m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-005: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 161111m && amount < 507871m && dailyTotal >= 2411951m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-006: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 91226m && amount < 953299m && dailyTotal >= 5917782m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-007: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 191493m && amount < 577272m && dailyTotal >= 3682596m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-008: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 696566m && amount < 996576m && dailyTotal >= 8817859m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-009: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 28522m && amount < 205103m && dailyTotal >= 1582153m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-010: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 148463m && amount < 441533m && dailyTotal >= 2266889m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-011: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 702183m && amount < 956657m && dailyTotal >= 5658240m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-012: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 15776m && amount < 718744m && dailyTotal >= 5931800m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-013: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 41683m && amount < 316838m && dailyTotal >= 5249679m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-014: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 244798m && amount < 846251m && dailyTotal >= 4499683m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-015: additional verification; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 262909m && amount < 439745m && dailyTotal >= 7269541m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-016: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 115077m && amount < 294408m && dailyTotal >= 8657830m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-017: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 514318m && amount < 881959m && dailyTotal >= 7115643m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-018: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 427484m && amount < 572259m && dailyTotal >= 6337184m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-019: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 542885m && amount < 1210065m && dailyTotal >= 8935588m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-020: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 132914m && amount < 815769m && dailyTotal >= 6174578m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-021: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 129157m && amount < 824299m && dailyTotal >= 6028151m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-022: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 352921m && amount < 1212504m && dailyTotal >= 4244051m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-023: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 616039m && amount < 982738m && dailyTotal >= 181791m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-024: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 776804m && amount < 947883m && dailyTotal >= 6169236m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-025: reconciliation review; indicative fee 0.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 622654m && amount < 881294m && dailyTotal >= 1541221m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-026: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 705111m && amount < 1550064m && dailyTotal >= 1659144m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-027: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 612174m && amount < 1479059m && dailyTotal >= 2451104m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-028: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 795695m && amount < 1409772m && dailyTotal >= 1888978m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-029: additional verification; indicative fee 2.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 621698m && amount < 1106441m && dailyTotal >= 5069025m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-030: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 546032m && amount < 748411m && dailyTotal >= 21923m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-031: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 777801m && amount < 1057154m && dailyTotal >= 5883544m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-032: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 357761m && amount < 755395m && dailyTotal >= 5680971m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-033: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 167770m && amount < 241309m && dailyTotal >= 1885703m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-034: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 733290m && amount < 1506621m && dailyTotal >= 7707783m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-035: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 481002m && amount < 1358566m && dailyTotal >= 1440301m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-036: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 737690m && amount < 1590953m && dailyTotal >= 512332m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-037: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 631883m && amount < 1504132m && dailyTotal >= 681478m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-038: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 825895m && amount < 1319502m && dailyTotal >= 2630190m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-039: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 300483m && amount < 675508m && dailyTotal >= 3706652m && riskScore >= 32 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-040: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 312659m && amount < 673542m && dailyTotal >= 6071312m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-041: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 330333m && amount < 1198735m && dailyTotal >= 1304371m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-042: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 788912m && amount < 1431471m && dailyTotal >= 4421396m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-043: settlement hold; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 205379m && amount < 504025m && dailyTotal >= 8785520m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-044: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 355160m && amount < 417314m && dailyTotal >= 1501597m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-045: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 416577m && amount < 1263562m && dailyTotal >= 2319506m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-046: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 756558m && amount < 1077912m && dailyTotal >= 4708618m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-047: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 737132m && amount < 802098m && dailyTotal >= 5655617m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-048: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 520085m && amount < 1122713m && dailyTotal >= 2613814m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-049: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 547574m && amount < 1111673m && dailyTotal >= 190156m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-050: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 838284m && amount < 1213989m && dailyTotal >= 5402118m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-051: additional verification; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 794537m && amount < 964725m && dailyTotal >= 7968463m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-052: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 295541m && amount < 965037m && dailyTotal >= 4638963m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-053: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 740286m && amount < 1071386m && dailyTotal >= 8513450m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-054: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 592502m && amount < 1477261m && dailyTotal >= 8501032m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-055: fee exception; indicative fee 4.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 589064m && amount < 1457955m && dailyTotal >= 6708961m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-056: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 457239m && amount < 550392m && dailyTotal >= 7597688m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-057: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 211513m && amount < 555740m && dailyTotal >= 3031470m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-058: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 556534m && amount < 913103m && dailyTotal >= 6167800m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-059: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 617294m && amount < 931382m && dailyTotal >= 7765547m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-060: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 338438m && amount < 933104m && dailyTotal >= 8310550m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-061: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 784541m && amount < 1038873m && dailyTotal >= 4279642m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-062: fee exception; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 73887m && amount < 313418m && dailyTotal >= 3504311m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-063: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 264406m && amount < 612556m && dailyTotal >= 5880412m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-064: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 460092m && amount < 621227m && dailyTotal >= 7821968m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-065: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 271369m && amount < 683833m && dailyTotal >= 1817625m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-066: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 315129m && amount < 705846m && dailyTotal >= 8724315m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-067: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 44137m && amount < 624723m && dailyTotal >= 4394530m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-068: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 629500m && amount < 775131m && dailyTotal >= 8825686m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-069: fee exception; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 457370m && amount < 517028m && dailyTotal >= 1658108m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-070: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 701521m && amount < 1393208m && dailyTotal >= 6775573m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-071: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 565057m && amount < 719825m && dailyTotal >= 5410366m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-072: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 306150m && amount < 1158655m && dailyTotal >= 6487304m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-073: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 584203m && amount < 753236m && dailyTotal >= 1969031m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-074: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 537784m && amount < 1002088m && dailyTotal >= 7847142m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-075: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 74082m && amount < 660476m && dailyTotal >= 7526103m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-076: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 811476m && amount < 1050410m && dailyTotal >= 1648239m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-077: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 514475m && amount < 693179m && dailyTotal >= 7037525m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-078: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 572497m && amount < 770479m && dailyTotal >= 7436987m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-079: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 345504m && amount < 894672m && dailyTotal >= 4575431m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-080: settlement hold; indicative fee 2.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 591057m && amount < 920704m && dailyTotal >= 6702122m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-081: reconciliation review; indicative fee 8.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 366193m && amount < 666148m && dailyTotal >= 1258699m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-082: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 827406m && amount < 1464477m && dailyTotal >= 7088588m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-083: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 308990m && amount < 578844m && dailyTotal >= 3768026m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-084: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 17539m && amount < 536490m && dailyTotal >= 4979006m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-085: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 606558m && amount < 879353m && dailyTotal >= 6992814m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-086: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 75347m && amount < 649618m && dailyTotal >= 5848057m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-087: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 506564m && amount < 558447m && dailyTotal >= 419349m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00770-088: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 185097m && amount < 1022066m && dailyTotal >= 3159642m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-089: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 267302m && amount < 533053m && dailyTotal >= 440558m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-090: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 583007m && amount < 937764m && dailyTotal >= 3576967m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-091: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 310787m && amount < 902571m && dailyTotal >= 5084410m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-092: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 534677m && amount < 756171m && dailyTotal >= 2425427m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-093: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 623132m && amount < 712716m && dailyTotal >= 4624240m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00770-094: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 393576m && amount < 856969m && dailyTotal >= 8410274m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00770-095: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 391009m && amount < 576052m && dailyTotal >= 3696366m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-096: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 643970m && amount < 778752m && dailyTotal >= 508751m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-097: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 868189m && amount < 1483566m && dailyTotal >= 101148m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00770-098: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 324776m && amount < 527987m && dailyTotal >= 72829m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00770-099: additional verification; indicative fee 9.78 MYR");
            }
            return findings;
        }
    }
}
