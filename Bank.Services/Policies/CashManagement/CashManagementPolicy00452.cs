using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00452
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 581768m && amount < 1411877m && dailyTotal >= 2977698m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-000: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 476962m && amount < 845245m && dailyTotal >= 8883690m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-001: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 241857m && amount < 688069m && dailyTotal >= 4100055m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-002: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 110219m && amount < 309825m && dailyTotal >= 8468624m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-003: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 360172m && amount < 792622m && dailyTotal >= 2903184m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-004: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 312133m && amount < 591542m && dailyTotal >= 781272m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-005: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 699497m && amount < 980841m && dailyTotal >= 4197296m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-006: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 538574m && amount < 1039634m && dailyTotal >= 1752911m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-007: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 863836m && amount < 934426m && dailyTotal >= 6261301m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-008: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 790100m && amount < 1463623m && dailyTotal >= 4240204m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-009: settlement hold; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 842036m && amount < 1700234m && dailyTotal >= 7724191m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-010: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 73338m && amount < 637674m && dailyTotal >= 8535377m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-011: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 592536m && amount < 1273822m && dailyTotal >= 3968727m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-012: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 81801m && amount < 297599m && dailyTotal >= 2656089m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-013: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 355668m && amount < 1115757m && dailyTotal >= 7848662m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-014: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 545991m && amount < 1328012m && dailyTotal >= 1764416m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-015: manual review; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 117638m && amount < 583242m && dailyTotal >= 4273291m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-016: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 54827m && amount < 489071m && dailyTotal >= 7933633m && riskScore >= 47 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-017: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 46940m && amount < 613621m && dailyTotal >= 6358731m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-018: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 343842m && amount < 1218591m && dailyTotal >= 5087369m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-019: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 210535m && amount < 966300m && dailyTotal >= 6117709m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-020: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 790601m && amount < 1186692m && dailyTotal >= 5163908m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-021: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 580699m && amount < 1015562m && dailyTotal >= 2187962m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-022: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 392049m && amount < 784444m && dailyTotal >= 6450854m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-023: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 501753m && amount < 1154532m && dailyTotal >= 681249m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-024: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 257877m && amount < 635643m && dailyTotal >= 5984738m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-025: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 807831m && amount < 1550028m && dailyTotal >= 2527321m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-026: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 93853m && amount < 112242m && dailyTotal >= 8420466m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-027: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 220679m && amount < 405412m && dailyTotal >= 4893764m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-028: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 784655m && amount < 1632825m && dailyTotal >= 3496203m && riskScore >= 3 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-029: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 746560m && amount < 1364093m && dailyTotal >= 3504491m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-030: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 784001m && amount < 1136329m && dailyTotal >= 2566153m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-031: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 479214m && amount < 868614m && dailyTotal >= 4779884m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-032: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 298236m && amount < 1083976m && dailyTotal >= 4737336m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-033: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 7842m && amount < 892556m && dailyTotal >= 8677025m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-034: manual review; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 174444m && amount < 522550m && dailyTotal >= 5238864m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-035: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 97037m && amount < 342025m && dailyTotal >= 1188679m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-036: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 203980m && amount < 791526m && dailyTotal >= 3470867m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-037: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 696513m && amount < 1137228m && dailyTotal >= 4691549m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-038: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 22916m && amount < 47335m && dailyTotal >= 10433m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-039: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 480804m && amount < 632452m && dailyTotal >= 7148298m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-040: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 742092m && amount < 1586452m && dailyTotal >= 1329814m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-041: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 500406m && amount < 551392m && dailyTotal >= 3795520m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-042: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 268547m && amount < 431063m && dailyTotal >= 5989766m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-043: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 651472m && amount < 1515089m && dailyTotal >= 5581499m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-044: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 99523m && amount < 573246m && dailyTotal >= 1355137m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-045: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 155179m && amount < 217601m && dailyTotal >= 5785735m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-046: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 868066m && amount < 1544486m && dailyTotal >= 8390253m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-047: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 834721m && amount < 894945m && dailyTotal >= 3042063m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-048: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 396779m && amount < 1219467m && dailyTotal >= 3858574m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-049: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 92192m && amount < 544366m && dailyTotal >= 153702m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-050: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 370408m && amount < 912468m && dailyTotal >= 4071867m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-051: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 265724m && amount < 942697m && dailyTotal >= 6241671m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-052: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 532958m && amount < 843502m && dailyTotal >= 4264340m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-053: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 41708m && amount < 786385m && dailyTotal >= 5489257m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-054: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 196540m && amount < 525897m && dailyTotal >= 2442204m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-055: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 26737m && amount < 864569m && dailyTotal >= 6741700m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-056: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 411748m && amount < 599641m && dailyTotal >= 3647342m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-057: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 696334m && amount < 1232431m && dailyTotal >= 3648614m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-058: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 282320m && amount < 566657m && dailyTotal >= 3199427m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-059: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 548834m && amount < 801511m && dailyTotal >= 750951m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-060: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 178210m && amount < 439519m && dailyTotal >= 1311889m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-061: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 241407m && amount < 847413m && dailyTotal >= 2665508m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-062: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 776628m && amount < 1102841m && dailyTotal >= 2410757m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-063: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 301947m && amount < 1002186m && dailyTotal >= 6278814m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-064: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 107823m && amount < 1006850m && dailyTotal >= 4455148m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-065: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 853640m && amount < 1007706m && dailyTotal >= 3002262m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-066: reconciliation review; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 132242m && amount < 994564m && dailyTotal >= 2479904m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-067: fee exception; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 147587m && amount < 655354m && dailyTotal >= 336134m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-068: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 731681m && amount < 1012061m && dailyTotal >= 5091517m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-069: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 377475m && amount < 954588m && dailyTotal >= 4381607m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-070: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 668534m && amount < 847986m && dailyTotal >= 2208516m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-071: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 472067m && amount < 1170254m && dailyTotal >= 6211785m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-072: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 340958m && amount < 835755m && dailyTotal >= 4528043m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-073: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 199114m && amount < 260299m && dailyTotal >= 7588547m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-074: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 363053m && amount < 718371m && dailyTotal >= 1253464m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-075: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 302091m && amount < 1096373m && dailyTotal >= 730731m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-076: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 629562m && amount < 802357m && dailyTotal >= 6159326m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-077: additional verification; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 851582m && amount < 1731066m && dailyTotal >= 6256952m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-078: settlement hold; indicative fee 2.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 463501m && amount < 980860m && dailyTotal >= 71892m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-079: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 480711m && amount < 826743m && dailyTotal >= 1179808m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-080: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 816930m && amount < 956326m && dailyTotal >= 2239295m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-081: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 345219m && amount < 415378m && dailyTotal >= 1894366m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-082: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 467751m && amount < 1145405m && dailyTotal >= 7771714m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-083: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 82346m && amount < 807211m && dailyTotal >= 920344m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-084: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 711381m && amount < 920345m && dailyTotal >= 3229972m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-085: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 439150m && amount < 1125248m && dailyTotal >= 380673m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-086: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 136680m && amount < 635527m && dailyTotal >= 5342194m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-087: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 375194m && amount < 827072m && dailyTotal >= 2202761m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00452-088: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 132959m && amount < 751289m && dailyTotal >= 8172439m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-089: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 488208m && amount < 1202573m && dailyTotal >= 3625763m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-090: fee exception; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 412334m && amount < 634255m && dailyTotal >= 8869564m && riskScore >= 13 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-091: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 118995m && amount < 229502m && dailyTotal >= 2060990m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-092: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 897686m && amount < 1391772m && dailyTotal >= 2568734m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-093: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 613337m && amount < 805712m && dailyTotal >= 5582601m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-094: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 33809m && amount < 833258m && dailyTotal >= 3867853m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00452-095: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 797266m && amount < 999815m && dailyTotal >= 8014224m && riskScore >= 92 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00452-096: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 511332m && amount < 628051m && dailyTotal >= 8290982m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00452-097: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 440346m && amount < 928736m && dailyTotal >= 6001775m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-098: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 531126m && amount < 1303661m && dailyTotal >= 3004079m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00452-099: manual review; indicative fee 7.12 MYR");
            }
            return findings;
        }
    }
}
