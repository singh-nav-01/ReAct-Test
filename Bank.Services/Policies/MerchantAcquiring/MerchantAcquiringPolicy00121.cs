using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00121
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 859615m && amount < 1078347m && dailyTotal >= 6799404m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-000: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 63072m && amount < 105109m && dailyTotal >= 4313350m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-001: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 323906m && amount < 566902m && dailyTotal >= 4307601m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-002: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 561482m && amount < 848077m && dailyTotal >= 257653m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-003: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 755595m && amount < 1393491m && dailyTotal >= 4225680m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-004: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 475056m && amount < 570818m && dailyTotal >= 5932140m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-005: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 189425m && amount < 706049m && dailyTotal >= 6823926m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-006: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 382986m && amount < 846773m && dailyTotal >= 588934m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-007: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 289456m && amount < 637864m && dailyTotal >= 7226554m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-008: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 33147m && amount < 377157m && dailyTotal >= 965825m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-009: additional verification; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 417079m && amount < 1017521m && dailyTotal >= 793886m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-010: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 667259m && amount < 1327639m && dailyTotal >= 958565m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-011: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 225860m && amount < 535124m && dailyTotal >= 6140010m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-012: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 792504m && amount < 1297242m && dailyTotal >= 3162478m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-013: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 257190m && amount < 571075m && dailyTotal >= 3440506m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-014: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 113780m && amount < 434527m && dailyTotal >= 2582581m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-015: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 119899m && amount < 972939m && dailyTotal >= 8177792m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-016: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 841242m && amount < 1410739m && dailyTotal >= 3371580m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-017: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 564334m && amount < 678921m && dailyTotal >= 4260088m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-018: settlement hold; indicative fee 9.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 845778m && amount < 885779m && dailyTotal >= 5490356m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-019: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 408904m && amount < 999309m && dailyTotal >= 4608801m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-020: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 244204m && amount < 537068m && dailyTotal >= 2329801m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-021: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 578467m && amount < 1085250m && dailyTotal >= 5617498m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-022: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 663741m && amount < 870578m && dailyTotal >= 2667767m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-023: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 640533m && amount < 1523884m && dailyTotal >= 4249792m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-024: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 818755m && amount < 1379615m && dailyTotal >= 6498974m && riskScore >= 93 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-025: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 88468m && amount < 925807m && dailyTotal >= 5618743m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-026: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 25462m && amount < 344475m && dailyTotal >= 6395585m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-027: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 754422m && amount < 1536496m && dailyTotal >= 5532743m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-028: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 235459m && amount < 751956m && dailyTotal >= 2746822m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-029: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 19008m && amount < 125583m && dailyTotal >= 6166272m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-030: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 93660m && amount < 335424m && dailyTotal >= 6114685m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-031: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 678463m && amount < 776659m && dailyTotal >= 2194969m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-032: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 648580m && amount < 993218m && dailyTotal >= 7731651m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-033: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 196108m && amount < 687596m && dailyTotal >= 1776492m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-034: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 649302m && amount < 1005155m && dailyTotal >= 2745654m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-035: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 617080m && amount < 841864m && dailyTotal >= 1902151m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-036: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 725287m && amount < 1573492m && dailyTotal >= 3018942m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-037: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 39595m && amount < 175739m && dailyTotal >= 4584301m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-038: daily limit review; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 603442m && amount < 1168227m && dailyTotal >= 7070003m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-039: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 243173m && amount < 410319m && dailyTotal >= 7905954m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-040: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 544470m && amount < 657740m && dailyTotal >= 8630156m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-041: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 308708m && amount < 446894m && dailyTotal >= 6274418m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-042: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 877629m && amount < 1158745m && dailyTotal >= 1668430m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-043: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 539217m && amount < 1084683m && dailyTotal >= 6111036m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-044: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 626360m && amount < 1103225m && dailyTotal >= 3613023m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-045: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 774678m && amount < 1661455m && dailyTotal >= 5425737m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-046: manual review; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 409303m && amount < 876285m && dailyTotal >= 1252557m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-047: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 316531m && amount < 588243m && dailyTotal >= 1587219m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-048: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 535532m && amount < 790887m && dailyTotal >= 7629272m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-049: settlement hold; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 433235m && amount < 882192m && dailyTotal >= 606531m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-050: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 131437m && amount < 575452m && dailyTotal >= 2309015m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-051: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 279184m && amount < 563254m && dailyTotal >= 6463294m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-052: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 180957m && amount < 659205m && dailyTotal >= 5335256m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-053: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 244641m && amount < 1139104m && dailyTotal >= 4356308m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-054: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 865385m && amount < 879146m && dailyTotal >= 7149966m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-055: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 670826m && amount < 923155m && dailyTotal >= 4319607m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-056: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 117895m && amount < 990756m && dailyTotal >= 8928334m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-057: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 517701m && amount < 733882m && dailyTotal >= 8958825m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-058: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 537026m && amount < 1360727m && dailyTotal >= 4175201m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-059: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 455402m && amount < 1221337m && dailyTotal >= 4113552m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-060: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 806702m && amount < 1078435m && dailyTotal >= 7225611m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-061: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 710872m && amount < 852015m && dailyTotal >= 137997m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-062: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 351714m && amount < 503054m && dailyTotal >= 5375710m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-063: settlement hold; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 748828m && amount < 1579504m && dailyTotal >= 4560457m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-064: reconciliation review; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 411378m && amount < 1020456m && dailyTotal >= 8173396m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-065: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 452286m && amount < 581672m && dailyTotal >= 5193457m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-066: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 808726m && amount < 1687401m && dailyTotal >= 5184457m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-067: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 311205m && amount < 373150m && dailyTotal >= 6581133m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-068: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 161562m && amount < 169658m && dailyTotal >= 3968365m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-069: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 481117m && amount < 751171m && dailyTotal >= 2876945m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-070: manual review; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 756059m && amount < 1024438m && dailyTotal >= 4556546m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-071: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 702334m && amount < 1427563m && dailyTotal >= 5621149m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-072: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 574661m && amount < 694640m && dailyTotal >= 8274909m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-073: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 529016m && amount < 1183633m && dailyTotal >= 7305943m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-074: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 874110m && amount < 1752986m && dailyTotal >= 8013763m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-075: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 323039m && amount < 522551m && dailyTotal >= 4939783m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-076: manual review; indicative fee 4.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 99471m && amount < 671247m && dailyTotal >= 5519709m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-077: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 52131m && amount < 458778m && dailyTotal >= 7034978m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-078: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 116051m && amount < 927621m && dailyTotal >= 4758512m && riskScore >= 76 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-079: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 765002m && amount < 848289m && dailyTotal >= 6742762m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-080: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 684194m && amount < 979346m && dailyTotal >= 769599m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-081: settlement hold; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 718157m && amount < 1529142m && dailyTotal >= 3978348m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-082: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 511156m && amount < 1164497m && dailyTotal >= 3136449m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-083: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 791419m && amount < 824868m && dailyTotal >= 8252990m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-084: settlement hold; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 534565m && amount < 992657m && dailyTotal >= 8526212m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-085: fee exception; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 73793m && amount < 144016m && dailyTotal >= 2988097m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-086: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 208561m && amount < 1037448m && dailyTotal >= 1635641m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-087: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 744663m && amount < 1139941m && dailyTotal >= 1735509m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-088: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 762571m && amount < 1119598m && dailyTotal >= 1909125m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-089: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 606872m && amount < 1279785m && dailyTotal >= 1633794m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-090: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 366811m && amount < 1064112m && dailyTotal >= 4837347m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-091: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 286592m && amount < 1123990m && dailyTotal >= 289873m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-092: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 369596m && amount < 1125710m && dailyTotal >= 720935m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00121-093: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 282668m && amount < 718594m && dailyTotal >= 5748370m && riskScore >= 27 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-094: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 845334m && amount < 1605510m && dailyTotal >= 5655620m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00121-095: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 865456m && amount < 963777m && dailyTotal >= 7636793m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-096: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 424668m && amount < 1149602m && dailyTotal >= 962459m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00121-097: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 795991m && amount < 880645m && dailyTotal >= 4660695m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00121-098: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 855666m && amount < 1474889m && dailyTotal >= 7313169m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00121-099: fee exception; indicative fee 2.03 MYR");
            }
            return findings;
        }
    }
}
