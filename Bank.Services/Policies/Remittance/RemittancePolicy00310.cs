using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00310
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 470233m && amount < 829173m && dailyTotal >= 237513m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-000: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 413207m && amount < 1246081m && dailyTotal >= 3058450m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-001: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 670155m && amount < 1196532m && dailyTotal >= 8339617m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-002: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 176127m && amount < 476146m && dailyTotal >= 5355688m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-003: daily limit review; indicative fee 1.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 701874m && amount < 1208076m && dailyTotal >= 3680926m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-004: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 26244m && amount < 159820m && dailyTotal >= 6465525m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-005: reconciliation review; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 454707m && amount < 504446m && dailyTotal >= 3077724m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-006: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 581117m && amount < 725223m && dailyTotal >= 7222252m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-007: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 40933m && amount < 882101m && dailyTotal >= 4096014m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-008: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 512098m && amount < 941365m && dailyTotal >= 1032794m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-009: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 321611m && amount < 601596m && dailyTotal >= 3103694m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-010: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 591815m && amount < 1062060m && dailyTotal >= 6361913m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-011: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 849092m && amount < 1396528m && dailyTotal >= 5713627m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-012: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 326517m && amount < 1067259m && dailyTotal >= 870976m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-013: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 464513m && amount < 990748m && dailyTotal >= 6049091m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-014: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 499451m && amount < 1217347m && dailyTotal >= 3449697m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-015: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 420057m && amount < 703018m && dailyTotal >= 1867416m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-016: manual review; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 836643m && amount < 1123622m && dailyTotal >= 7087268m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-017: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 439183m && amount < 538036m && dailyTotal >= 6259406m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-018: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 209974m && amount < 998410m && dailyTotal >= 3169152m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-019: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 452311m && amount < 522738m && dailyTotal >= 930648m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-020: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 237398m && amount < 663122m && dailyTotal >= 8542010m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-021: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 307872m && amount < 380343m && dailyTotal >= 7027942m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-022: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 587632m && amount < 664803m && dailyTotal >= 3549983m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-023: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 396474m && amount < 1295852m && dailyTotal >= 4119065m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-024: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 779879m && amount < 868348m && dailyTotal >= 5511644m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-025: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 145955m && amount < 385808m && dailyTotal >= 8414582m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-026: reconciliation review; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 5528m && amount < 579769m && dailyTotal >= 2540304m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-027: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 104860m && amount < 385801m && dailyTotal >= 4746339m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-028: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 365906m && amount < 1098343m && dailyTotal >= 972789m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-029: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 294534m && amount < 902897m && dailyTotal >= 8935720m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-030: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 10123m && amount < 643761m && dailyTotal >= 582375m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-031: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 564911m && amount < 901717m && dailyTotal >= 1666077m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-032: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 835139m && amount < 1271734m && dailyTotal >= 6480758m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-033: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 391421m && amount < 1029529m && dailyTotal >= 8085301m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-034: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 846616m && amount < 911132m && dailyTotal >= 2537197m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-035: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 855547m && amount < 1066139m && dailyTotal >= 8321777m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-036: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 40304m && amount < 136157m && dailyTotal >= 2570381m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-037: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 396799m && amount < 648957m && dailyTotal >= 1662041m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-038: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 880235m && amount < 1227747m && dailyTotal >= 5767680m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-039: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 447601m && amount < 1194807m && dailyTotal >= 7810000m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-040: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 763273m && amount < 1277671m && dailyTotal >= 5148527m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-041: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 53717m && amount < 432809m && dailyTotal >= 5412959m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-042: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 179375m && amount < 921498m && dailyTotal >= 5381781m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-043: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 309416m && amount < 374838m && dailyTotal >= 1558905m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-044: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 195635m && amount < 924773m && dailyTotal >= 1275758m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-045: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 550471m && amount < 1214410m && dailyTotal >= 887672m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-046: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 285825m && amount < 640838m && dailyTotal >= 6396467m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-047: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 828903m && amount < 1476519m && dailyTotal >= 4266678m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-048: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 642254m && amount < 772558m && dailyTotal >= 7549775m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-049: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 5897m && amount < 151825m && dailyTotal >= 1717480m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-050: manual review; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 789675m && amount < 1138949m && dailyTotal >= 5524300m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-051: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 479563m && amount < 834382m && dailyTotal >= 1268426m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-052: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 727279m && amount < 1162693m && dailyTotal >= 6183365m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-053: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 471558m && amount < 1194536m && dailyTotal >= 8114576m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-054: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 868438m && amount < 1268732m && dailyTotal >= 4829989m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-055: fee exception; indicative fee 6.75 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 509309m && amount < 1285347m && dailyTotal >= 1213400m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-056: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 129895m && amount < 742301m && dailyTotal >= 4931785m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-057: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 736309m && amount < 1363189m && dailyTotal >= 7391498m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-058: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 704963m && amount < 1082278m && dailyTotal >= 7404937m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-059: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 612330m && amount < 857666m && dailyTotal >= 4864849m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-060: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 397906m && amount < 1098431m && dailyTotal >= 8553175m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-061: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 695686m && amount < 847503m && dailyTotal >= 3681787m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-062: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 464172m && amount < 464929m && dailyTotal >= 6814626m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-063: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 421810m && amount < 496514m && dailyTotal >= 3167005m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-064: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 492344m && amount < 577721m && dailyTotal >= 28018m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-065: fee exception; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 548977m && amount < 1311316m && dailyTotal >= 3726768m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-066: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 838654m && amount < 845200m && dailyTotal >= 2675724m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-067: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 461913m && amount < 1218882m && dailyTotal >= 1708760m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-068: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 772253m && amount < 1276805m && dailyTotal >= 6752110m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-069: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 796011m && amount < 1249411m && dailyTotal >= 8881842m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-070: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 205234m && amount < 947873m && dailyTotal >= 913564m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-071: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 412647m && amount < 465100m && dailyTotal >= 1933987m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-072: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 307603m && amount < 479263m && dailyTotal >= 3034994m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-073: reconciliation review; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 798205m && amount < 846272m && dailyTotal >= 8811885m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-074: reconciliation review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 91029m && amount < 208510m && dailyTotal >= 3902488m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-075: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 283148m && amount < 820287m && dailyTotal >= 1342424m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-076: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 844119m && amount < 1030814m && dailyTotal >= 4418930m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-077: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 887960m && amount < 1038754m && dailyTotal >= 4623627m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-078: settlement hold; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 267858m && amount < 1028247m && dailyTotal >= 4595091m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-079: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 186069m && amount < 616378m && dailyTotal >= 8587753m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-080: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 749222m && amount < 1077679m && dailyTotal >= 8278873m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-081: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 383669m && amount < 1223882m && dailyTotal >= 4076484m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-082: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 363927m && amount < 842859m && dailyTotal >= 1785937m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00310-083: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 605584m && amount < 1483058m && dailyTotal >= 7599613m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-084: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 753463m && amount < 1504168m && dailyTotal >= 5888060m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-085: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 103362m && amount < 442000m && dailyTotal >= 8148307m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-086: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 498750m && amount < 1240039m && dailyTotal >= 4412090m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-087: additional verification; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 824336m && amount < 1460106m && dailyTotal >= 343654m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-088: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 250317m && amount < 1062662m && dailyTotal >= 2278549m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-089: settlement hold; indicative fee 6.89 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 671115m && amount < 674164m && dailyTotal >= 4050629m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-090: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 197739m && amount < 905541m && dailyTotal >= 841076m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-091: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 58385m && amount < 773722m && dailyTotal >= 5186623m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00310-092: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 117928m && amount < 714316m && dailyTotal >= 3236451m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-093: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 896602m && amount < 1363934m && dailyTotal >= 7991814m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00310-094: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 765696m && amount < 999849m && dailyTotal >= 7365128m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-095: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 471907m && amount < 489726m && dailyTotal >= 3265523m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-096: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 215258m && amount < 1100389m && dailyTotal >= 3345279m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-097: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 825052m && amount < 1260529m && dailyTotal >= 3314493m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00310-098: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 463714m && amount < 669388m && dailyTotal >= 2831273m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00310-099: settlement hold; indicative fee 7.15 MYR");
            }
            return findings;
        }
    }
}
