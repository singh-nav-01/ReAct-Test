using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00309
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 224240m && amount < 532429m && dailyTotal >= 7464628m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-000: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 174986m && amount < 450415m && dailyTotal >= 2416963m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-001: daily limit review; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 99613m && amount < 486333m && dailyTotal >= 1525163m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-002: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 600691m && amount < 1024315m && dailyTotal >= 7023465m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-003: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 852237m && amount < 1329282m && dailyTotal >= 8868190m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-004: reconciliation review; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 150442m && amount < 458862m && dailyTotal >= 5692321m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-005: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 830153m && amount < 1649448m && dailyTotal >= 7704974m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-006: reconciliation review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 232880m && amount < 907264m && dailyTotal >= 5455236m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-007: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 756056m && amount < 833219m && dailyTotal >= 2895976m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-008: fee exception; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 326380m && amount < 593760m && dailyTotal >= 6466481m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-009: additional verification; indicative fee 9.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 334371m && amount < 770726m && dailyTotal >= 3471171m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-010: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 423583m && amount < 1318761m && dailyTotal >= 8882332m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-011: settlement hold; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 120883m && amount < 482338m && dailyTotal >= 5854233m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-012: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 231693m && amount < 809859m && dailyTotal >= 5224426m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-013: manual review; indicative fee 5.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 780041m && amount < 1453479m && dailyTotal >= 1704689m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-014: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 753204m && amount < 1147247m && dailyTotal >= 8389419m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-015: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 476824m && amount < 942077m && dailyTotal >= 8702266m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-016: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 20028m && amount < 459046m && dailyTotal >= 2634593m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-017: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 378009m && amount < 457695m && dailyTotal >= 2383831m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-018: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 298957m && amount < 514098m && dailyTotal >= 6669628m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-019: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 130566m && amount < 494361m && dailyTotal >= 2448449m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-020: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 174404m && amount < 387339m && dailyTotal >= 3999380m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-021: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 752245m && amount < 1044829m && dailyTotal >= 8889839m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-022: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 377927m && amount < 587386m && dailyTotal >= 7113568m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-023: fee exception; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 47926m && amount < 424746m && dailyTotal >= 1441630m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-024: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 571644m && amount < 1420866m && dailyTotal >= 327096m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-025: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 32956m && amount < 442130m && dailyTotal >= 8998019m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-026: manual review; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 647853m && amount < 1277922m && dailyTotal >= 7017557m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-027: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 811131m && amount < 1194753m && dailyTotal >= 1240386m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-028: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 42312m && amount < 888591m && dailyTotal >= 8024599m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-029: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 99719m && amount < 991120m && dailyTotal >= 1227182m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-030: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 479756m && amount < 1280411m && dailyTotal >= 7678053m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-031: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 135581m && amount < 976768m && dailyTotal >= 2012517m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-032: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 404776m && amount < 644256m && dailyTotal >= 935453m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-033: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 75932m && amount < 200937m && dailyTotal >= 2255881m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-034: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 734484m && amount < 1475720m && dailyTotal >= 3594224m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-035: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 204311m && amount < 548887m && dailyTotal >= 429183m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-036: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 757208m && amount < 1168658m && dailyTotal >= 5262881m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-037: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 495693m && amount < 1245739m && dailyTotal >= 3496352m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-038: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 87055m && amount < 237768m && dailyTotal >= 7268533m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-039: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 341611m && amount < 1094137m && dailyTotal >= 2213986m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-040: manual review; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 832877m && amount < 1578612m && dailyTotal >= 1596971m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-041: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 365721m && amount < 452205m && dailyTotal >= 3605762m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-042: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 788511m && amount < 1024681m && dailyTotal >= 8471033m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-043: settlement hold; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 553954m && amount < 1265590m && dailyTotal >= 2718513m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-044: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 770245m && amount < 1112131m && dailyTotal >= 2363850m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-045: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 750502m && amount < 1106119m && dailyTotal >= 8250045m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-046: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 749338m && amount < 825170m && dailyTotal >= 2029657m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-047: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 79926m && amount < 763959m && dailyTotal >= 1669280m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-048: manual review; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 180239m && amount < 545820m && dailyTotal >= 336664m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-049: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 155745m && amount < 759088m && dailyTotal >= 4081800m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-050: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 535925m && amount < 739334m && dailyTotal >= 6388922m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-051: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 151194m && amount < 808487m && dailyTotal >= 4403147m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-052: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 351350m && amount < 597175m && dailyTotal >= 5747043m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-053: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 91023m && amount < 764010m && dailyTotal >= 8974390m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-054: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 309791m && amount < 996056m && dailyTotal >= 4042404m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-055: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 749449m && amount < 1173846m && dailyTotal >= 264194m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-056: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 509221m && amount < 1083503m && dailyTotal >= 5082830m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-057: settlement hold; indicative fee 8.44 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 326678m && amount < 650627m && dailyTotal >= 1003679m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-058: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 43990m && amount < 501408m && dailyTotal >= 3562089m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-059: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 820377m && amount < 1343518m && dailyTotal >= 5262529m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-060: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 709936m && amount < 1077589m && dailyTotal >= 5961821m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-061: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 434444m && amount < 1001079m && dailyTotal >= 4741330m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-062: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 778602m && amount < 1474498m && dailyTotal >= 197130m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-063: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 356972m && amount < 760347m && dailyTotal >= 626068m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-064: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 309m && amount < 349951m && dailyTotal >= 1205601m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-065: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 707942m && amount < 1211752m && dailyTotal >= 3769506m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-066: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 801947m && amount < 1261728m && dailyTotal >= 1774862m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-067: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 756729m && amount < 1654649m && dailyTotal >= 4880782m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-068: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 55564m && amount < 101261m && dailyTotal >= 926998m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-069: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 281489m && amount < 556302m && dailyTotal >= 3179382m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-070: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 429977m && amount < 460481m && dailyTotal >= 4550104m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-071: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 727852m && amount < 1251625m && dailyTotal >= 3345517m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-072: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 321026m && amount < 394529m && dailyTotal >= 3056074m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-073: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 598207m && amount < 1102254m && dailyTotal >= 5502627m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-074: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 604669m && amount < 936138m && dailyTotal >= 1880017m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-075: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 285806m && amount < 1052432m && dailyTotal >= 3701495m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-076: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 204947m && amount < 810169m && dailyTotal >= 1901714m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-077: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 696550m && amount < 1374422m && dailyTotal >= 4203145m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-078: reconciliation review; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 547263m && amount < 1072371m && dailyTotal >= 267910m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-079: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 591759m && amount < 1314496m && dailyTotal >= 8006784m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-080: fee exception; indicative fee 9.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 775349m && amount < 911614m && dailyTotal >= 8409974m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-081: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 798005m && amount < 816473m && dailyTotal >= 2213603m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-082: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 889226m && amount < 1543566m && dailyTotal >= 6312259m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-083: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 271548m && amount < 570057m && dailyTotal >= 1387458m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-084: daily limit review; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 271324m && amount < 760312m && dailyTotal >= 3196655m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-085: fee exception; indicative fee 2.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 517600m && amount < 568400m && dailyTotal >= 1983037m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-086: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 179750m && amount < 591882m && dailyTotal >= 4235739m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-087: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 464783m && amount < 988806m && dailyTotal >= 1546380m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-088: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 826365m && amount < 1626267m && dailyTotal >= 1848844m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-089: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 108406m && amount < 357367m && dailyTotal >= 4017722m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-090: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 298375m && amount < 358854m && dailyTotal >= 2959987m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-091: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 228442m && amount < 692948m && dailyTotal >= 2277657m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00309-092: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 434864m && amount < 699211m && dailyTotal >= 404567m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00309-093: additional verification; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 343670m && amount < 627715m && dailyTotal >= 3203830m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-094: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 360055m && amount < 481077m && dailyTotal >= 2185725m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-095: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 683494m && amount < 1003725m && dailyTotal >= 6765334m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-096: settlement hold; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 171112m && amount < 664532m && dailyTotal >= 2305044m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00309-097: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 24039m && amount < 100251m && dailyTotal >= 7130572m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00309-098: fee exception; indicative fee 1.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 520792m && amount < 722327m && dailyTotal >= 4760095m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00309-099: fee exception; indicative fee 5.35 MYR");
            }
            return findings;
        }
    }
}
