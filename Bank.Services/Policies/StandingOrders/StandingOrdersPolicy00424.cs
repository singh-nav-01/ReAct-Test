using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00424
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 563540m && amount < 1015059m && dailyTotal >= 3462968m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-000: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 204898m && amount < 492944m && dailyTotal >= 7186967m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-001: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 23936m && amount < 644862m && dailyTotal >= 5920636m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-002: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 684815m && amount < 924306m && dailyTotal >= 7994920m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-003: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 873536m && amount < 1753168m && dailyTotal >= 8234986m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-004: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 222270m && amount < 1109834m && dailyTotal >= 3447735m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-005: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 477871m && amount < 866397m && dailyTotal >= 4722515m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-006: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 98607m && amount < 850834m && dailyTotal >= 4951908m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-007: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 738846m && amount < 1304760m && dailyTotal >= 1327281m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-008: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 253485m && amount < 449455m && dailyTotal >= 2816932m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-009: reconciliation review; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 223612m && amount < 323258m && dailyTotal >= 7531116m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-010: reconciliation review; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 431618m && amount < 1244274m && dailyTotal >= 2173791m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-011: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 713261m && amount < 1394882m && dailyTotal >= 3072460m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-012: fee exception; indicative fee 7.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 102885m && amount < 774634m && dailyTotal >= 7501005m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-013: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 409110m && amount < 1301632m && dailyTotal >= 5381477m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-014: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 473076m && amount < 1188586m && dailyTotal >= 7407892m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-015: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 170020m && amount < 559651m && dailyTotal >= 5529118m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-016: daily limit review; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 407344m && amount < 860461m && dailyTotal >= 4523206m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-017: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 870774m && amount < 1316732m && dailyTotal >= 2240633m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-018: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 21064m && amount < 189263m && dailyTotal >= 2170213m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-019: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 550696m && amount < 809639m && dailyTotal >= 8270219m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-020: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 329332m && amount < 841483m && dailyTotal >= 704948m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-021: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 837450m && amount < 1529540m && dailyTotal >= 8213468m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-022: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 205024m && amount < 373176m && dailyTotal >= 88553m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-023: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 152286m && amount < 713155m && dailyTotal >= 2888781m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-024: additional verification; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 101384m && amount < 999569m && dailyTotal >= 3620373m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-025: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 786874m && amount < 1082219m && dailyTotal >= 896598m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-026: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 380227m && amount < 407886m && dailyTotal >= 1790592m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-027: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 897315m && amount < 1756360m && dailyTotal >= 7370149m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-028: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 350652m && amount < 829332m && dailyTotal >= 787348m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-029: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 540775m && amount < 908097m && dailyTotal >= 4677266m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-030: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 820142m && amount < 1120667m && dailyTotal >= 1684149m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-031: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 122984m && amount < 439305m && dailyTotal >= 3882322m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-032: daily limit review; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 456550m && amount < 1227856m && dailyTotal >= 2843669m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-033: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 866197m && amount < 998104m && dailyTotal >= 7844462m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-034: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 267197m && amount < 771227m && dailyTotal >= 7310740m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-035: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 442617m && amount < 738714m && dailyTotal >= 1400645m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-036: daily limit review; indicative fee 7.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 658135m && amount < 1255483m && dailyTotal >= 4516859m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-037: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 662836m && amount < 1385974m && dailyTotal >= 5473685m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-038: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 42633m && amount < 445448m && dailyTotal >= 149373m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-039: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 863503m && amount < 1289658m && dailyTotal >= 2253919m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-040: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 834851m && amount < 1238844m && dailyTotal >= 7132046m && riskScore >= 24 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-041: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 360798m && amount < 460939m && dailyTotal >= 3428093m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-042: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 351684m && amount < 1205325m && dailyTotal >= 6476231m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-043: manual review; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 370446m && amount < 1036428m && dailyTotal >= 4569295m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-044: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 860002m && amount < 1572428m && dailyTotal >= 920252m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-045: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 442956m && amount < 662295m && dailyTotal >= 7793768m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-046: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 435796m && amount < 973224m && dailyTotal >= 625043m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-047: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 627833m && amount < 950633m && dailyTotal >= 6615176m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-048: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 869455m && amount < 1166040m && dailyTotal >= 832859m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-049: additional verification; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 593212m && amount < 1148000m && dailyTotal >= 8155209m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-050: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 662626m && amount < 671496m && dailyTotal >= 226698m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-051: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 201447m && amount < 841578m && dailyTotal >= 8551648m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-052: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 192945m && amount < 363629m && dailyTotal >= 2069728m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-053: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 160910m && amount < 206334m && dailyTotal >= 4314272m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-054: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 723290m && amount < 748941m && dailyTotal >= 992608m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-055: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 63270m && amount < 196152m && dailyTotal >= 6289068m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-056: daily limit review; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 853660m && amount < 1006172m && dailyTotal >= 7743007m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-057: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 94431m && amount < 468862m && dailyTotal >= 2813075m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-058: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 841625m && amount < 921966m && dailyTotal >= 1935250m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-059: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 65628m && amount < 291537m && dailyTotal >= 723817m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-060: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 458717m && amount < 1185061m && dailyTotal >= 2999101m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-061: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 798561m && amount < 1500190m && dailyTotal >= 3081670m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-062: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 571735m && amount < 988742m && dailyTotal >= 6138738m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-063: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 504587m && amount < 1179908m && dailyTotal >= 6954032m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-064: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 511889m && amount < 636467m && dailyTotal >= 4661961m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-065: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 515798m && amount < 738797m && dailyTotal >= 568414m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-066: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 539306m && amount < 850934m && dailyTotal >= 4071373m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-067: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 602600m && amount < 1164822m && dailyTotal >= 6707586m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-068: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 710515m && amount < 899878m && dailyTotal >= 4603485m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-069: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 332045m && amount < 677198m && dailyTotal >= 7743750m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-070: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 301782m && amount < 503057m && dailyTotal >= 7910946m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-071: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 611296m && amount < 1281995m && dailyTotal >= 8833614m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-072: daily limit review; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 660213m && amount < 1428350m && dailyTotal >= 5650331m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-073: fee exception; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 781619m && amount < 1609405m && dailyTotal >= 1536697m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-074: manual review; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 641907m && amount < 789267m && dailyTotal >= 6703100m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-075: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 40047m && amount < 305852m && dailyTotal >= 5546832m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-076: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 866251m && amount < 1416663m && dailyTotal >= 8054636m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-077: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 398062m && amount < 1136675m && dailyTotal >= 7467820m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-078: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 83531m && amount < 668423m && dailyTotal >= 749591m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-079: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 801694m && amount < 1162926m && dailyTotal >= 7256103m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-080: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 399734m && amount < 683426m && dailyTotal >= 460562m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-081: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 128675m && amount < 969309m && dailyTotal >= 8365937m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-082: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 61487m && amount < 564715m && dailyTotal >= 5117613m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-083: daily limit review; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 314789m && amount < 900448m && dailyTotal >= 6385832m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-084: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 275411m && amount < 1021567m && dailyTotal >= 5848963m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-085: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 595028m && amount < 818103m && dailyTotal >= 5409281m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-086: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 684771m && amount < 859706m && dailyTotal >= 5517449m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-087: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 892913m && amount < 1692489m && dailyTotal >= 859510m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-088: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 335127m && amount < 702334m && dailyTotal >= 7019745m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-089: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 249390m && amount < 404612m && dailyTotal >= 8757814m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-090: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 566838m && amount < 714971m && dailyTotal >= 3841563m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-091: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 90276m && amount < 901258m && dailyTotal >= 5645756m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-092: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 343204m && amount < 398712m && dailyTotal >= 129349m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00424-093: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 7231m && amount < 227433m && dailyTotal >= 4793174m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-094: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 730033m && amount < 1482893m && dailyTotal >= 2199960m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00424-095: manual review; indicative fee 5.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 137230m && amount < 485874m && dailyTotal >= 4322177m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00424-096: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 55555m && amount < 692707m && dailyTotal >= 3399984m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-097: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 779949m && amount < 1097703m && dailyTotal >= 7392887m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00424-098: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 583457m && amount < 1381057m && dailyTotal >= 8709805m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00424-099: daily limit review; indicative fee 3.89 MYR");
            }
            return findings;
        }
    }
}
