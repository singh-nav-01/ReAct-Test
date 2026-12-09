using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00216
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 810796m && amount < 1600005m && dailyTotal >= 7109586m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-000: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 143141m && amount < 474046m && dailyTotal >= 3789446m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-001: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 366878m && amount < 1026923m && dailyTotal >= 8837671m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-002: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 113178m && amount < 690328m && dailyTotal >= 5040140m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-003: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 338982m && amount < 870002m && dailyTotal >= 3465416m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-004: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 136585m && amount < 696444m && dailyTotal >= 8863034m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-005: reconciliation review; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 655820m && amount < 787449m && dailyTotal >= 7083079m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-006: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 470844m && amount < 707700m && dailyTotal >= 8912291m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-007: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 345553m && amount < 585142m && dailyTotal >= 8580858m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-008: manual review; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 804100m && amount < 1091908m && dailyTotal >= 8219392m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-009: reconciliation review; indicative fee 0.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 876810m && amount < 1484593m && dailyTotal >= 7913753m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-010: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 740659m && amount < 748543m && dailyTotal >= 1571849m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-011: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 289630m && amount < 1187885m && dailyTotal >= 8438253m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-012: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 328220m && amount < 1066943m && dailyTotal >= 4840322m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-013: reconciliation review; indicative fee 8.84 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 482866m && amount < 796015m && dailyTotal >= 2633576m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-014: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 486378m && amount < 702349m && dailyTotal >= 669455m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-015: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 773234m && amount < 1095241m && dailyTotal >= 369906m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-016: manual review; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 327372m && amount < 828152m && dailyTotal >= 4146429m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-017: daily limit review; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 131202m && amount < 946551m && dailyTotal >= 45640m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-018: settlement hold; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 420665m && amount < 465700m && dailyTotal >= 3992628m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-019: settlement hold; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 432152m && amount < 479628m && dailyTotal >= 1453712m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-020: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 645641m && amount < 842013m && dailyTotal >= 708628m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-021: settlement hold; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 832611m && amount < 1325392m && dailyTotal >= 8757897m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-022: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 673900m && amount < 1538280m && dailyTotal >= 7848639m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-023: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 710414m && amount < 1161814m && dailyTotal >= 5921138m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-024: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 215736m && amount < 308058m && dailyTotal >= 7087886m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-025: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 395543m && amount < 1200911m && dailyTotal >= 5606983m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-026: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 250433m && amount < 661076m && dailyTotal >= 158885m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-027: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 452545m && amount < 492769m && dailyTotal >= 1501612m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-028: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 705831m && amount < 1434007m && dailyTotal >= 3789958m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-029: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 146965m && amount < 941960m && dailyTotal >= 4355879m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-030: fee exception; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 253867m && amount < 281467m && dailyTotal >= 2311826m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-031: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 218102m && amount < 549353m && dailyTotal >= 8083906m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-032: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 432368m && amount < 855204m && dailyTotal >= 5733671m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-033: settlement hold; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 516615m && amount < 1384641m && dailyTotal >= 2447703m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-034: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 194766m && amount < 360426m && dailyTotal >= 4996487m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-035: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 798783m && amount < 1239261m && dailyTotal >= 8578347m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-036: manual review; indicative fee 3.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 191188m && amount < 266003m && dailyTotal >= 1384091m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-037: additional verification; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 99721m && amount < 928656m && dailyTotal >= 4883001m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-038: additional verification; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 140260m && amount < 253113m && dailyTotal >= 8732783m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-039: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 193074m && amount < 341893m && dailyTotal >= 1756576m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-040: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 760969m && amount < 1243864m && dailyTotal >= 8872113m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-041: manual review; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 182517m && amount < 675028m && dailyTotal >= 5222142m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-042: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 459001m && amount < 858846m && dailyTotal >= 7293077m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-043: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 198102m && amount < 1090540m && dailyTotal >= 7326212m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-044: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 358249m && amount < 548739m && dailyTotal >= 127349m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-045: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 306463m && amount < 482481m && dailyTotal >= 1247711m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-046: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 783885m && amount < 1650058m && dailyTotal >= 3536100m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-047: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 830068m && amount < 1713319m && dailyTotal >= 194082m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-048: daily limit review; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 359107m && amount < 777770m && dailyTotal >= 3522441m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-049: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 366910m && amount < 1079427m && dailyTotal >= 5711772m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-050: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 253536m && amount < 774071m && dailyTotal >= 759226m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-051: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 898286m && amount < 1686031m && dailyTotal >= 862955m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-052: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 394589m && amount < 1068094m && dailyTotal >= 6453354m && riskScore >= 5 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-053: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 359124m && amount < 522988m && dailyTotal >= 3262009m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-054: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 423390m && amount < 998414m && dailyTotal >= 1647750m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-055: settlement hold; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 31098m && amount < 69876m && dailyTotal >= 4760969m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-056: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 477130m && amount < 1146675m && dailyTotal >= 2441392m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-057: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 307124m && amount < 469044m && dailyTotal >= 1495225m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-058: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 675518m && amount < 984006m && dailyTotal >= 7011306m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-059: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 60795m && amount < 907715m && dailyTotal >= 2292912m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-060: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 434053m && amount < 742159m && dailyTotal >= 6264833m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-061: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 462149m && amount < 1236414m && dailyTotal >= 4849875m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-062: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 422195m && amount < 808643m && dailyTotal >= 2743021m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-063: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 600012m && amount < 858898m && dailyTotal >= 6079380m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-064: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 843193m && amount < 1469893m && dailyTotal >= 1258022m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-065: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 618615m && amount < 696717m && dailyTotal >= 5173385m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-066: settlement hold; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 175247m && amount < 670264m && dailyTotal >= 6076170m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-067: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 362109m && amount < 1055036m && dailyTotal >= 8009241m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-068: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 54741m && amount < 231878m && dailyTotal >= 2644368m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-069: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 401392m && amount < 657374m && dailyTotal >= 8892194m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-070: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 815653m && amount < 1038521m && dailyTotal >= 5201037m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-071: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 393932m && amount < 748526m && dailyTotal >= 7142029m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-072: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 763506m && amount < 926862m && dailyTotal >= 2618742m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-073: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 640751m && amount < 1075581m && dailyTotal >= 1504236m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-074: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 697704m && amount < 1528855m && dailyTotal >= 3678686m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-075: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 325586m && amount < 1004620m && dailyTotal >= 1395477m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-076: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 402531m && amount < 638694m && dailyTotal >= 2356037m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-077: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 442918m && amount < 862649m && dailyTotal >= 8266599m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-078: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 55545m && amount < 63349m && dailyTotal >= 71326m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-079: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 507107m && amount < 521756m && dailyTotal >= 1992726m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-080: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 405741m && amount < 1283143m && dailyTotal >= 3722763m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-081: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 650643m && amount < 1127370m && dailyTotal >= 2636379m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-082: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 285034m && amount < 643390m && dailyTotal >= 8207644m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-083: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 1630m && amount < 759292m && dailyTotal >= 1252168m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-084: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 643091m && amount < 1256583m && dailyTotal >= 3489185m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-085: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 501316m && amount < 593762m && dailyTotal >= 2928968m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-086: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 841181m && amount < 944298m && dailyTotal >= 5125536m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-087: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 309859m && amount < 778121m && dailyTotal >= 5941957m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-088: reconciliation review; indicative fee 3.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 508286m && amount < 878805m && dailyTotal >= 2043547m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-089: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 830160m && amount < 1481384m && dailyTotal >= 324345m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-090: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 398846m && amount < 877527m && dailyTotal >= 8325233m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-091: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 563549m && amount < 1050639m && dailyTotal >= 4801905m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-092: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 852476m && amount < 1520079m && dailyTotal >= 1899380m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-093: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 172615m && amount < 779763m && dailyTotal >= 3602370m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00216-094: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 798382m && amount < 1424272m && dailyTotal >= 7215532m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00216-095: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 371309m && amount < 617083m && dailyTotal >= 846981m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-096: additional verification; indicative fee 3.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 861340m && amount < 881714m && dailyTotal >= 5349200m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00216-097: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 795397m && amount < 1087069m && dailyTotal >= 483700m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00216-098: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 629636m && amount < 649500m && dailyTotal >= 6359652m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00216-099: fee exception; indicative fee 1.91 MYR");
            }
            return findings;
        }
    }
}
