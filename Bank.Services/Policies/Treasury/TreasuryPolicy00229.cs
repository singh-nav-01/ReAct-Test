using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00229
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 463739m && amount < 796463m && dailyTotal >= 364658m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-000: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 538908m && amount < 1073480m && dailyTotal >= 3054110m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-001: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 564666m && amount < 574296m && dailyTotal >= 7641503m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-002: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 410187m && amount < 1084254m && dailyTotal >= 3661301m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-003: reconciliation review; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 59353m && amount < 141405m && dailyTotal >= 5172629m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-004: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 647486m && amount < 1269297m && dailyTotal >= 2038539m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-005: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 298369m && amount < 1055827m && dailyTotal >= 1519671m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-006: additional verification; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 77839m && amount < 676403m && dailyTotal >= 147688m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-007: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 46811m && amount < 265559m && dailyTotal >= 3347235m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-008: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 406045m && amount < 1023339m && dailyTotal >= 1729090m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-009: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 583935m && amount < 1342471m && dailyTotal >= 1198065m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-010: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 550060m && amount < 1340324m && dailyTotal >= 6449281m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-011: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 591229m && amount < 1012363m && dailyTotal >= 5300885m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-012: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 727362m && amount < 967081m && dailyTotal >= 1451926m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-013: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 325868m && amount < 623538m && dailyTotal >= 6266038m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-014: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 514140m && amount < 1080562m && dailyTotal >= 851232m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-015: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 276435m && amount < 1123261m && dailyTotal >= 2750252m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-016: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 688692m && amount < 1072485m && dailyTotal >= 3789257m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-017: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 296312m && amount < 934265m && dailyTotal >= 7499698m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-018: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 126277m && amount < 731669m && dailyTotal >= 340657m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-019: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 509344m && amount < 955074m && dailyTotal >= 731537m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-020: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 860853m && amount < 1241888m && dailyTotal >= 7147310m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-021: settlement hold; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 556567m && amount < 866640m && dailyTotal >= 2490006m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-022: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 386748m && amount < 509362m && dailyTotal >= 1813293m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-023: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 745071m && amount < 894841m && dailyTotal >= 3350948m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-024: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 482023m && amount < 690386m && dailyTotal >= 8835334m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-025: additional verification; indicative fee 8.97 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 531005m && amount < 694315m && dailyTotal >= 6552817m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-026: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 143730m && amount < 747218m && dailyTotal >= 5302401m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-027: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 843984m && amount < 1670339m && dailyTotal >= 5235204m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-028: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 368245m && amount < 1069201m && dailyTotal >= 3650298m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-029: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 231547m && amount < 341141m && dailyTotal >= 6395180m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-030: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 323802m && amount < 785226m && dailyTotal >= 8399392m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-031: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 779389m && amount < 1113492m && dailyTotal >= 1995146m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-032: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 161190m && amount < 956707m && dailyTotal >= 3601273m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-033: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 66907m && amount < 858277m && dailyTotal >= 7258086m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-034: settlement hold; indicative fee 0.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 206443m && amount < 830556m && dailyTotal >= 7457103m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-035: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 486225m && amount < 755406m && dailyTotal >= 4989734m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-036: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 243704m && amount < 932722m && dailyTotal >= 7237045m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-037: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 118824m && amount < 189395m && dailyTotal >= 5004418m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-038: daily limit review; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 675889m && amount < 711443m && dailyTotal >= 4376350m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-039: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 215804m && amount < 298505m && dailyTotal >= 4705071m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-040: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 386148m && amount < 923557m && dailyTotal >= 980521m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-041: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 257654m && amount < 392515m && dailyTotal >= 8351179m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-042: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 249797m && amount < 584729m && dailyTotal >= 6063947m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-043: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 659932m && amount < 1310622m && dailyTotal >= 6536817m && riskScore >= 73 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-044: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 3070m && amount < 242468m && dailyTotal >= 6193175m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-045: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 350019m && amount < 408344m && dailyTotal >= 2623241m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-046: fee exception; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 99440m && amount < 243186m && dailyTotal >= 6622399m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-047: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 735735m && amount < 1432258m && dailyTotal >= 6293516m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-048: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 32039m && amount < 297900m && dailyTotal >= 7275882m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-049: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 43140m && amount < 680696m && dailyTotal >= 945779m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-050: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 751595m && amount < 1232860m && dailyTotal >= 8802701m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-051: daily limit review; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 732117m && amount < 817990m && dailyTotal >= 2553328m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-052: reconciliation review; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 719610m && amount < 1530318m && dailyTotal >= 973613m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-053: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 165487m && amount < 693505m && dailyTotal >= 990900m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-054: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 435265m && amount < 467616m && dailyTotal >= 1473448m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-055: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 31565m && amount < 786508m && dailyTotal >= 8735038m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-056: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 770455m && amount < 808633m && dailyTotal >= 3706859m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-057: manual review; indicative fee 5.40 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 516476m && amount < 1326225m && dailyTotal >= 1424156m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-058: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 612805m && amount < 845105m && dailyTotal >= 8608964m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-059: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 616944m && amount < 681199m && dailyTotal >= 5082355m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-060: settlement hold; indicative fee 0.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 200511m && amount < 671410m && dailyTotal >= 5680836m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-061: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 390810m && amount < 1110100m && dailyTotal >= 5578759m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-062: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 745712m && amount < 1194730m && dailyTotal >= 5869061m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-063: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 675341m && amount < 1449890m && dailyTotal >= 5621164m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-064: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 68616m && amount < 286078m && dailyTotal >= 3796204m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-065: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 472719m && amount < 872623m && dailyTotal >= 528210m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-066: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 7269m && amount < 25124m && dailyTotal >= 2760877m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-067: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 688075m && amount < 1323489m && dailyTotal >= 3229979m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-068: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 839760m && amount < 1025484m && dailyTotal >= 203549m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-069: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 729282m && amount < 1426464m && dailyTotal >= 4410022m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-070: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 768551m && amount < 1337851m && dailyTotal >= 7762875m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-071: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 796336m && amount < 1685272m && dailyTotal >= 2006265m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-072: additional verification; indicative fee 7.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 720158m && amount < 1508433m && dailyTotal >= 5036274m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-073: settlement hold; indicative fee 7.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 37861m && amount < 225658m && dailyTotal >= 7738202m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-074: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 159173m && amount < 376426m && dailyTotal >= 4212351m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-075: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 849617m && amount < 1178359m && dailyTotal >= 1246614m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-076: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 225349m && amount < 854607m && dailyTotal >= 1703312m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-077: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 88352m && amount < 778491m && dailyTotal >= 431582m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-078: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 150324m && amount < 231994m && dailyTotal >= 6294941m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-079: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 798379m && amount < 1658714m && dailyTotal >= 4280792m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-080: fee exception; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 385567m && amount < 1160045m && dailyTotal >= 3544455m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-081: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 888920m && amount < 1222175m && dailyTotal >= 7867005m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-082: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 613589m && amount < 1073967m && dailyTotal >= 6052399m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-083: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 792437m && amount < 1691483m && dailyTotal >= 72918m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-084: settlement hold; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 339319m && amount < 678497m && dailyTotal >= 286955m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-085: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 705703m && amount < 860857m && dailyTotal >= 2182950m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-086: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 427713m && amount < 810959m && dailyTotal >= 7635477m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00229-087: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 109111m && amount < 509093m && dailyTotal >= 1786265m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00229-088: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 94977m && amount < 333954m && dailyTotal >= 6352205m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-089: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 422211m && amount < 492954m && dailyTotal >= 7024257m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-090: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 12238m && amount < 143813m && dailyTotal >= 7869729m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-091: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 597070m && amount < 1305780m && dailyTotal >= 3945649m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-092: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 759495m && amount < 1084380m && dailyTotal >= 3171895m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-093: daily limit review; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 238805m && amount < 1094041m && dailyTotal >= 3693395m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-094: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 584949m && amount < 1483653m && dailyTotal >= 5998385m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-095: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 630730m && amount < 778374m && dailyTotal >= 8023464m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-096: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 804327m && amount < 959651m && dailyTotal >= 4013525m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00229-097: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 305572m && amount < 474625m && dailyTotal >= 1955268m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00229-098: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 328953m && amount < 693019m && dailyTotal >= 8674272m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00229-099: fee exception; indicative fee 8.07 MYR");
            }
            return findings;
        }
    }
}
