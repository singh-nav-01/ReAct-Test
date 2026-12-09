using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00026
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 665818m && amount < 693680m && dailyTotal >= 7091682m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-000: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 295686m && amount < 793359m && dailyTotal >= 1802490m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-001: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 20147m && amount < 441027m && dailyTotal >= 5062293m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-002: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 163672m && amount < 748371m && dailyTotal >= 5413518m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-003: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 385963m && amount < 820271m && dailyTotal >= 5978537m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-004: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 98491m && amount < 583342m && dailyTotal >= 2811091m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-005: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 836845m && amount < 1058024m && dailyTotal >= 7959344m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-006: additional verification; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 823223m && amount < 1342615m && dailyTotal >= 5866390m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-007: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 159685m && amount < 579303m && dailyTotal >= 5269544m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-008: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 315118m && amount < 682888m && dailyTotal >= 3904032m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-009: fee exception; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 178704m && amount < 421466m && dailyTotal >= 3622396m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-010: settlement hold; indicative fee 7.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 888193m && amount < 1643176m && dailyTotal >= 2627532m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-011: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 616115m && amount < 796973m && dailyTotal >= 1612726m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-012: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 306106m && amount < 1078612m && dailyTotal >= 1205204m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-013: fee exception; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 176991m && amount < 591122m && dailyTotal >= 782433m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-014: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 339218m && amount < 1077980m && dailyTotal >= 3062744m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-015: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 583066m && amount < 967361m && dailyTotal >= 8489141m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-016: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 379685m && amount < 706571m && dailyTotal >= 87792m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-017: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 235847m && amount < 520159m && dailyTotal >= 1508920m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-018: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 563683m && amount < 777740m && dailyTotal >= 7618162m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-019: manual review; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 122675m && amount < 273020m && dailyTotal >= 8412450m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-020: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 293709m && amount < 418327m && dailyTotal >= 3602710m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-021: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 826465m && amount < 1405188m && dailyTotal >= 6620364m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-022: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 545695m && amount < 653392m && dailyTotal >= 5392351m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-023: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 819452m && amount < 1360894m && dailyTotal >= 4433051m && riskScore >= 73 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-024: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 245532m && amount < 751722m && dailyTotal >= 4429188m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-025: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 212965m && amount < 426911m && dailyTotal >= 3480693m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-026: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 341139m && amount < 1082173m && dailyTotal >= 8557308m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-027: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 69820m && amount < 934249m && dailyTotal >= 1275014m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-028: daily limit review; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 324889m && amount < 396970m && dailyTotal >= 1805433m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-029: fee exception; indicative fee 9.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 186449m && amount < 575612m && dailyTotal >= 858864m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-030: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 773036m && amount < 789365m && dailyTotal >= 5164468m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-031: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 361301m && amount < 514063m && dailyTotal >= 2154092m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-032: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 163763m && amount < 1019125m && dailyTotal >= 4817849m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-033: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 260037m && amount < 1056691m && dailyTotal >= 6250259m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-034: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 174749m && amount < 1057190m && dailyTotal >= 6874773m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-035: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 246887m && amount < 486495m && dailyTotal >= 270620m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-036: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 651986m && amount < 1086755m && dailyTotal >= 6882383m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-037: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 694305m && amount < 1295672m && dailyTotal >= 553399m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-038: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 729289m && amount < 1422169m && dailyTotal >= 8897939m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-039: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 166923m && amount < 333747m && dailyTotal >= 666434m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-040: daily limit review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 845274m && amount < 1104099m && dailyTotal >= 5456338m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-041: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 477246m && amount < 1371841m && dailyTotal >= 7359602m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-042: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 846748m && amount < 941999m && dailyTotal >= 439850m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-043: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 505794m && amount < 694876m && dailyTotal >= 6646663m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-044: fee exception; indicative fee 8.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 38556m && amount < 492164m && dailyTotal >= 3933770m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-045: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 128534m && amount < 1004818m && dailyTotal >= 988693m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-046: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 241044m && amount < 487905m && dailyTotal >= 4517816m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-047: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 26348m && amount < 804370m && dailyTotal >= 797852m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-048: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 522224m && amount < 1305926m && dailyTotal >= 334557m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-049: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 771860m && amount < 1512026m && dailyTotal >= 1056032m && riskScore >= 76 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-050: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 68230m && amount < 766526m && dailyTotal >= 5912560m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-051: manual review; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 477974m && amount < 1364505m && dailyTotal >= 2622061m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-052: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 702073m && amount < 1475056m && dailyTotal >= 2770768m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-053: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 333466m && amount < 858058m && dailyTotal >= 5366814m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-054: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 610316m && amount < 905663m && dailyTotal >= 8708325m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-055: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 263712m && amount < 1147758m && dailyTotal >= 2901205m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-056: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 4346m && amount < 112732m && dailyTotal >= 1661408m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-057: settlement hold; indicative fee 9.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 109658m && amount < 580218m && dailyTotal >= 779478m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-058: reconciliation review; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 579949m && amount < 789664m && dailyTotal >= 8689251m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-059: reconciliation review; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 549608m && amount < 1168143m && dailyTotal >= 6223824m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-060: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 413402m && amount < 680353m && dailyTotal >= 4703358m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-061: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 246973m && amount < 973723m && dailyTotal >= 4841731m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-062: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 331777m && amount < 1134903m && dailyTotal >= 8506123m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-063: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 539719m && amount < 998626m && dailyTotal >= 5798474m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-064: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 615250m && amount < 1323427m && dailyTotal >= 1011205m && riskScore >= 77 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-065: daily limit review; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 259801m && amount < 846071m && dailyTotal >= 6424931m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-066: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 724128m && amount < 1607516m && dailyTotal >= 5267085m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-067: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 788133m && amount < 1569023m && dailyTotal >= 30120m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-068: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 764501m && amount < 1027215m && dailyTotal >= 1777001m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-069: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 451806m && amount < 556081m && dailyTotal >= 7465118m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-070: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 308733m && amount < 640481m && dailyTotal >= 1798969m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-071: manual review; indicative fee 2.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 681744m && amount < 759164m && dailyTotal >= 5244459m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-072: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 189186m && amount < 792857m && dailyTotal >= 928137m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-073: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 648106m && amount < 1345316m && dailyTotal >= 331058m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-074: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 341110m && amount < 397254m && dailyTotal >= 8663294m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-075: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 282992m && amount < 1161909m && dailyTotal >= 5884736m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-076: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 786830m && amount < 1628119m && dailyTotal >= 6935751m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-077: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 5137m && amount < 381968m && dailyTotal >= 4409990m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-078: fee exception; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 402399m && amount < 994657m && dailyTotal >= 8124830m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-079: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 169087m && amount < 404948m && dailyTotal >= 1905509m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-080: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 290913m && amount < 1136009m && dailyTotal >= 6334094m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-081: manual review; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 728559m && amount < 860446m && dailyTotal >= 249134m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-082: reconciliation review; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 416648m && amount < 718786m && dailyTotal >= 2581365m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-083: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 412856m && amount < 1219628m && dailyTotal >= 2824381m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-084: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 784941m && amount < 1423032m && dailyTotal >= 6613272m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-085: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 87338m && amount < 240234m && dailyTotal >= 478971m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-086: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 746490m && amount < 1318471m && dailyTotal >= 7014996m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-087: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 775778m && amount < 1369776m && dailyTotal >= 1077486m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-088: settlement hold; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 128381m && amount < 814811m && dailyTotal >= 3700653m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-089: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 820522m && amount < 1265237m && dailyTotal >= 5672633m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-090: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 871622m && amount < 1610121m && dailyTotal >= 1328848m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-091: fee exception; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 683890m && amount < 1476452m && dailyTotal >= 39860m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00026-092: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 767712m && amount < 1234649m && dailyTotal >= 8537896m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-093: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 323215m && amount < 651951m && dailyTotal >= 5295667m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-094: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 275976m && amount < 851352m && dailyTotal >= 270124m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-095: reconciliation review; indicative fee 5.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 521886m && amount < 1197010m && dailyTotal >= 1644699m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00026-096: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 793439m && amount < 1614932m && dailyTotal >= 3519027m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00026-097: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 73288m && amount < 323049m && dailyTotal >= 2676877m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00026-098: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 29494m && amount < 791140m && dailyTotal >= 7867590m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00026-099: settlement hold; indicative fee 9.22 MYR");
            }
            return findings;
        }
    }
}
