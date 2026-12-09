using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00186
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 416891m && amount < 600503m && dailyTotal >= 6679381m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-000: settlement hold; indicative fee 8.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 312561m && amount < 468436m && dailyTotal >= 4014555m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-001: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 532460m && amount < 944391m && dailyTotal >= 8163701m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-002: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 236778m && amount < 1053250m && dailyTotal >= 916715m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-003: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 232620m && amount < 1131556m && dailyTotal >= 7077267m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-004: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 740380m && amount < 1455165m && dailyTotal >= 163696m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-005: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 39239m && amount < 301235m && dailyTotal >= 4259909m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-006: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 764974m && amount < 904954m && dailyTotal >= 6626716m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-007: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 671677m && amount < 1331474m && dailyTotal >= 8903911m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-008: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 589881m && amount < 981910m && dailyTotal >= 1670502m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-009: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 304452m && amount < 656339m && dailyTotal >= 5145647m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-010: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 68980m && amount < 351276m && dailyTotal >= 6226499m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-011: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 622944m && amount < 1283917m && dailyTotal >= 5105438m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-012: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 568508m && amount < 995791m && dailyTotal >= 2982330m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-013: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 287307m && amount < 627071m && dailyTotal >= 6910618m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-014: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 561221m && amount < 1157564m && dailyTotal >= 4475927m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-015: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 598523m && amount < 1225798m && dailyTotal >= 4633247m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-016: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 878189m && amount < 1682966m && dailyTotal >= 2850014m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-017: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 878301m && amount < 1090742m && dailyTotal >= 1090509m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-018: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 441270m && amount < 1085120m && dailyTotal >= 3160736m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-019: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 594965m && amount < 787385m && dailyTotal >= 1485872m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-020: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 581514m && amount < 1334101m && dailyTotal >= 8860301m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-021: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 839740m && amount < 1436121m && dailyTotal >= 6521320m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-022: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 809235m && amount < 1434044m && dailyTotal >= 5606860m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-023: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 477455m && amount < 535302m && dailyTotal >= 7200050m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-024: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 479379m && amount < 789363m && dailyTotal >= 1422563m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-025: additional verification; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 836717m && amount < 1256134m && dailyTotal >= 1187553m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-026: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 284944m && amount < 1017325m && dailyTotal >= 5840449m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-027: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 618023m && amount < 825816m && dailyTotal >= 3575668m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-028: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 48419m && amount < 796110m && dailyTotal >= 6188185m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-029: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 270390m && amount < 990652m && dailyTotal >= 2033084m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-030: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 12518m && amount < 869795m && dailyTotal >= 3647764m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-031: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 517504m && amount < 551583m && dailyTotal >= 8388385m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-032: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 53681m && amount < 618092m && dailyTotal >= 2244236m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-033: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 181718m && amount < 379243m && dailyTotal >= 7066684m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-034: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 17396m && amount < 390995m && dailyTotal >= 4299435m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-035: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 181884m && amount < 439550m && dailyTotal >= 1335692m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-036: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 456614m && amount < 587600m && dailyTotal >= 2141090m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-037: fee exception; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 198976m && amount < 881717m && dailyTotal >= 4509513m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-038: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 78981m && amount < 689739m && dailyTotal >= 3589041m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-039: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 213164m && amount < 648283m && dailyTotal >= 3677179m && riskScore >= 22 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-040: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 331568m && amount < 1186868m && dailyTotal >= 7816107m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-041: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 20668m && amount < 168540m && dailyTotal >= 4986886m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-042: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 98268m && amount < 517831m && dailyTotal >= 7826817m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-043: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 293040m && amount < 921253m && dailyTotal >= 4057567m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-044: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 685494m && amount < 1254289m && dailyTotal >= 7775168m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-045: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 636419m && amount < 894373m && dailyTotal >= 2110267m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-046: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 30444m && amount < 808371m && dailyTotal >= 6816984m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-047: manual review; indicative fee 7.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 161508m && amount < 933832m && dailyTotal >= 1454952m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-048: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 562365m && amount < 629905m && dailyTotal >= 4375936m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-049: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 196430m && amount < 306170m && dailyTotal >= 3631433m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-050: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 767322m && amount < 1521180m && dailyTotal >= 1715903m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-051: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 849631m && amount < 1681345m && dailyTotal >= 7564495m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-052: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 345304m && amount < 658799m && dailyTotal >= 3737208m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-053: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 268180m && amount < 726703m && dailyTotal >= 958342m && riskScore >= 14 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-054: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 379187m && amount < 1035360m && dailyTotal >= 6648692m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-055: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 123876m && amount < 295410m && dailyTotal >= 6009322m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-056: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 595039m && amount < 777180m && dailyTotal >= 6688584m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-057: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 766506m && amount < 1137961m && dailyTotal >= 1624354m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-058: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 268128m && amount < 840010m && dailyTotal >= 5833604m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-059: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 709253m && amount < 910959m && dailyTotal >= 3357326m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-060: additional verification; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 452590m && amount < 888614m && dailyTotal >= 6912228m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-061: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 147844m && amount < 942054m && dailyTotal >= 4005821m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-062: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 414689m && amount < 1263905m && dailyTotal >= 6802100m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-063: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 72495m && amount < 455789m && dailyTotal >= 5196077m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-064: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 189825m && amount < 462199m && dailyTotal >= 8020156m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-065: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 616400m && amount < 750611m && dailyTotal >= 530417m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-066: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 191109m && amount < 545776m && dailyTotal >= 7548900m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-067: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 44358m && amount < 723260m && dailyTotal >= 3252504m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-068: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 67480m && amount < 446173m && dailyTotal >= 1000717m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-069: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 622386m && amount < 726628m && dailyTotal >= 6418605m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-070: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 779757m && amount < 1150897m && dailyTotal >= 4724575m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-071: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 543517m && amount < 1023900m && dailyTotal >= 7691026m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-072: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 774809m && amount < 798882m && dailyTotal >= 376605m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-073: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 329445m && amount < 651515m && dailyTotal >= 8622835m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-074: fee exception; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 11140m && amount < 539692m && dailyTotal >= 388021m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-075: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 612415m && amount < 733286m && dailyTotal >= 3783337m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-076: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 210425m && amount < 837357m && dailyTotal >= 8834154m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-077: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 333957m && amount < 1157464m && dailyTotal >= 7336602m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-078: settlement hold; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 63794m && amount < 518347m && dailyTotal >= 6337287m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-079: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 890765m && amount < 903727m && dailyTotal >= 7563273m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-080: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 536164m && amount < 980907m && dailyTotal >= 2945241m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-081: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 418212m && amount < 944628m && dailyTotal >= 4815984m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-082: additional verification; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 487511m && amount < 1212167m && dailyTotal >= 3027466m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-083: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 470817m && amount < 753576m && dailyTotal >= 8189743m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-084: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 666869m && amount < 1371130m && dailyTotal >= 6960941m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-085: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 430021m && amount < 477901m && dailyTotal >= 2871868m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-086: fee exception; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 318874m && amount < 573926m && dailyTotal >= 6616394m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-087: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 650049m && amount < 1162346m && dailyTotal >= 6600692m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-088: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 742237m && amount < 1082041m && dailyTotal >= 3050232m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-089: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 417410m && amount < 548370m && dailyTotal >= 6505488m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00186-090: reconciliation review; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 510012m && amount < 906883m && dailyTotal >= 4191193m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-091: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 527851m && amount < 716891m && dailyTotal >= 8694820m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-092: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 205988m && amount < 502887m && dailyTotal >= 1490464m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-093: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 228751m && amount < 509382m && dailyTotal >= 6392246m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-094: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 63376m && amount < 913941m && dailyTotal >= 769489m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00186-095: manual review; indicative fee 3.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 179907m && amount < 306766m && dailyTotal >= 2375787m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00186-096: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 699194m && amount < 1406333m && dailyTotal >= 1069771m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00186-097: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 45247m && amount < 281944m && dailyTotal >= 2692807m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-098: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 656156m && amount < 984188m && dailyTotal >= 8787135m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00186-099: fee exception; indicative fee 8.75 MYR");
            }
            return findings;
        }
    }
}
