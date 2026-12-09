using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00154
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 411735m && amount < 1047906m && dailyTotal >= 6030426m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-000: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 460328m && amount < 549743m && dailyTotal >= 8483702m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-001: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 678698m && amount < 1295546m && dailyTotal >= 1476021m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-002: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 374883m && amount < 1201650m && dailyTotal >= 2892515m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-003: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 317416m && amount < 853992m && dailyTotal >= 6017825m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-004: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 701668m && amount < 1171813m && dailyTotal >= 514843m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-005: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 4885m && amount < 903441m && dailyTotal >= 7381323m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-006: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 86849m && amount < 176371m && dailyTotal >= 3261358m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-007: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 558797m && amount < 1323732m && dailyTotal >= 6983097m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-008: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 346722m && amount < 385435m && dailyTotal >= 7454890m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-009: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 854064m && amount < 1087022m && dailyTotal >= 2680810m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-010: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 621382m && amount < 1402734m && dailyTotal >= 6777800m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-011: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 247317m && amount < 597616m && dailyTotal >= 5946261m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-012: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 581434m && amount < 714316m && dailyTotal >= 6882563m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-013: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 266386m && amount < 764196m && dailyTotal >= 131524m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-014: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 624977m && amount < 1343856m && dailyTotal >= 928225m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-015: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 54121m && amount < 230940m && dailyTotal >= 6955801m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-016: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 195597m && amount < 627011m && dailyTotal >= 7208716m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-017: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 709299m && amount < 1218545m && dailyTotal >= 5153349m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-018: daily limit review; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 660648m && amount < 1547223m && dailyTotal >= 6416551m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-019: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 891681m && amount < 1624735m && dailyTotal >= 3380941m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-020: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 317462m && amount < 772521m && dailyTotal >= 5471506m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-021: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 23978m && amount < 95200m && dailyTotal >= 6288015m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-022: fee exception; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 90875m && amount < 364011m && dailyTotal >= 4505148m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-023: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 671849m && amount < 894097m && dailyTotal >= 4399083m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-024: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 422048m && amount < 1169536m && dailyTotal >= 72098m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-025: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 172066m && amount < 207092m && dailyTotal >= 2794691m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-026: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 488646m && amount < 590435m && dailyTotal >= 3553248m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-027: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 839300m && amount < 1613368m && dailyTotal >= 4358005m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-028: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 561563m && amount < 1402081m && dailyTotal >= 6556627m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-029: fee exception; indicative fee 7.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 716882m && amount < 763955m && dailyTotal >= 8533121m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-030: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 884260m && amount < 1734334m && dailyTotal >= 6569935m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-031: settlement hold; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 298003m && amount < 1189494m && dailyTotal >= 6660308m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-032: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 166712m && amount < 470320m && dailyTotal >= 7197282m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-033: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 696734m && amount < 948931m && dailyTotal >= 4316065m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-034: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 698286m && amount < 831428m && dailyTotal >= 4176292m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-035: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 442799m && amount < 1313219m && dailyTotal >= 4890353m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-036: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 450639m && amount < 929258m && dailyTotal >= 2311176m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-037: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 245358m && amount < 623246m && dailyTotal >= 2334115m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-038: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 682536m && amount < 1237215m && dailyTotal >= 770901m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-039: fee exception; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 106757m && amount < 979155m && dailyTotal >= 5926832m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-040: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 257110m && amount < 691971m && dailyTotal >= 556217m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-041: settlement hold; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 272158m && amount < 601992m && dailyTotal >= 1924968m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-042: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 424136m && amount < 1246568m && dailyTotal >= 7127060m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-043: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 868572m && amount < 1269313m && dailyTotal >= 6926132m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-044: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 54575m && amount < 272663m && dailyTotal >= 5700485m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-045: settlement hold; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 25692m && amount < 458385m && dailyTotal >= 5117853m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-046: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 32422m && amount < 158585m && dailyTotal >= 5267051m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-047: manual review; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 484236m && amount < 839649m && dailyTotal >= 1109084m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-048: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 287619m && amount < 1100042m && dailyTotal >= 411350m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-049: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 876286m && amount < 1347047m && dailyTotal >= 7643232m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-050: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 799738m && amount < 1264186m && dailyTotal >= 5455809m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-051: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 830520m && amount < 897243m && dailyTotal >= 4909926m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-052: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 23978m && amount < 665375m && dailyTotal >= 6685296m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-053: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 131723m && amount < 404072m && dailyTotal >= 8272904m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-054: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 123699m && amount < 155741m && dailyTotal >= 2230492m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-055: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 349660m && amount < 686902m && dailyTotal >= 4489559m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-056: additional verification; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 203299m && amount < 353323m && dailyTotal >= 3445876m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-057: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 523993m && amount < 836675m && dailyTotal >= 412418m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-058: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 390494m && amount < 957509m && dailyTotal >= 7512104m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-059: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 261679m && amount < 929408m && dailyTotal >= 723517m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-060: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 120090m && amount < 947676m && dailyTotal >= 2750671m && riskScore >= 4 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-061: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 268870m && amount < 981075m && dailyTotal >= 2191894m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-062: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 546089m && amount < 746749m && dailyTotal >= 8588473m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-063: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 557209m && amount < 789164m && dailyTotal >= 4207540m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-064: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 212720m && amount < 663263m && dailyTotal >= 3147692m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-065: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 28082m && amount < 602482m && dailyTotal >= 7272529m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-066: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 303958m && amount < 500235m && dailyTotal >= 6694474m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-067: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 130771m && amount < 485579m && dailyTotal >= 3572295m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-068: fee exception; indicative fee 0.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 420661m && amount < 625956m && dailyTotal >= 5493434m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-069: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 562558m && amount < 805703m && dailyTotal >= 7330322m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-070: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 678675m && amount < 997944m && dailyTotal >= 4105541m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-071: fee exception; indicative fee 0.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 212240m && amount < 247594m && dailyTotal >= 4094198m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-072: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 169982m && amount < 639264m && dailyTotal >= 7004404m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-073: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 668241m && amount < 1287479m && dailyTotal >= 5287210m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-074: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 519601m && amount < 772790m && dailyTotal >= 4449323m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-075: reconciliation review; indicative fee 1.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 588947m && amount < 1275019m && dailyTotal >= 7170624m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-076: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 684858m && amount < 1578383m && dailyTotal >= 2140226m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-077: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 227289m && amount < 381371m && dailyTotal >= 2967334m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-078: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 49644m && amount < 813172m && dailyTotal >= 8564322m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-079: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 891324m && amount < 979221m && dailyTotal >= 5693448m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-080: fee exception; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 273049m && amount < 371095m && dailyTotal >= 7592058m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-081: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 290986m && amount < 773780m && dailyTotal >= 8422987m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-082: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 14099m && amount < 803970m && dailyTotal >= 5183592m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-083: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 462809m && amount < 1320513m && dailyTotal >= 6570524m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-084: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 628336m && amount < 1360710m && dailyTotal >= 420700m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-085: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 845588m && amount < 1262720m && dailyTotal >= 8497507m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-086: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 704225m && amount < 1384629m && dailyTotal >= 3929892m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-087: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 545121m && amount < 1118106m && dailyTotal >= 755738m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-088: manual review; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 515555m && amount < 853992m && dailyTotal >= 8477521m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-089: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 898203m && amount < 1511119m && dailyTotal >= 8772470m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00154-090: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 6493m && amount < 221930m && dailyTotal >= 662408m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-091: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 471769m && amount < 562386m && dailyTotal >= 7470989m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-092: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 34433m && amount < 705341m && dailyTotal >= 1927022m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00154-093: manual review; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 612618m && amount < 857697m && dailyTotal >= 3950013m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-094: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 667883m && amount < 920377m && dailyTotal >= 579555m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-095: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 226750m && amount < 774183m && dailyTotal >= 8527447m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00154-096: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 183429m && amount < 298184m && dailyTotal >= 1730798m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-097: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 560965m && amount < 726210m && dailyTotal >= 7175091m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00154-098: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 580131m && amount < 987506m && dailyTotal >= 5431775m && riskScore >= 80 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00154-099: reconciliation review; indicative fee 3.06 MYR");
            }
            return findings;
        }
    }
}
